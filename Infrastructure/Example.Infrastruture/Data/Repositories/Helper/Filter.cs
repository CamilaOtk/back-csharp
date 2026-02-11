using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Example.Infrastruture.Data.Repositories.Helper
{
    public class Filter
    {
        public static string RecuperarPaginacao(int? page, int? perPage, out int? offset)
        {
            offset = null;

            if (!page.HasValue || !perPage.HasValue)
                return null;

            offset = perPage * (page - 1);

            return $"OFFSET @{nameof(offset)} ROWS " +
                   $"FETCH NEXT @{nameof(perPage)} ROWS ONLY ";
        }

        public static string RecuperarFiltros(string filtro, string tabela = null)
        {
            string query = null;
            tabela = tabela != null ? $"{tabela}." : string.Empty;

            var comandos = new[]
            {
                new { Query = "'${0}' in ('${1}')", SQL = $"{tabela}${{0}} IN (${{1}})"},
                new { Query = "'${0}' between '${1}', '${2}'", SQL = $"{tabela}${{0}} BETWEEN ${{1}} AND ${{2}}"},
                new { Query = "isnull('${0}', '${1}') '${2}' '${3}'", SQL = $"ISNULL({tabela}${{0}}, ${{1}}) ${{2}} ${{3}}"},
                new { Query = "${0} is null", SQL = $"{tabela}${{0}} IS NULL"},
                new { Query = "${0} is not null", SQL = $"{tabela}${{0}} IS NOT NULL"},
                new { Query = "${0} eq '${1}'", SQL = $"{tabela}${{0}} = '${{1}}'"},
                new { Query = "${0} ne '${1}'", SQL = $"{tabela}${{0}} <> '${{1}}'"},
                new { Query = "${0} gt '${1}'", SQL = $"CONVERT(NVARCHAR(MAX), {tabela}${{0}}) > '${{1}}'"},
                new { Query = "${0} gt ${1}", SQL = $"{tabela}${{0}} > ${{1}}"},
                new { Query = "${0} ge '${1}'", SQL = $"CONVERT(NVARCHAR(MAX), {tabela}${{0}}) >= '${{1}}'"},
                new { Query = "${0} ge ${1}", SQL = $"{tabela}${{0}} >= ${{1}}"},
                new { Query = "${0} lt '${1}'", SQL = $"CONVERT(NVARCHAR(MAX), {tabela}${{0}}) < '${{1}}'"},
                new { Query = "${0} lt ${1}", SQL = $"{tabela}${{0}} < ${{1}}"},
                new { Query = "${0} le '${1}'", SQL = $"CONVERT(NVARCHAR(MAX), {tabela}${{0}}) <= '${{1}}'"},
                new { Query = "${0} le ${1}", SQL = $"{tabela}${{0}} <= ${{1}}"},
                new { Query = "startswith(${0},'${1}')", SQL = $"{tabela}${{0}} LIKE '${{1}}%'"},
                new { Query = "substringofdt('${0}', ${1})", SQL = $"CONVERT(VARCHAR(25), {tabela}${{1}}, 126) LIKE '%${{0}}%'"},
                new { Query = @"\!?substringof('${0}', ${1})\!?", SQL = $"{tabela}${{1}} LIKE '%${{0}}%'"},
                new { Query = "endswith(${0},'${1}')", SQL = $"{tabela}${{0}} LIKE '%${{1}}'"},
                new { Query = "${0} eqd '${1}'", SQL = $"{tabela}${{0}} = '${{1}}'"},
                new { Query = "${0} gtd '${1}'", SQL = $"CONVERT(DATE, {tabela}${{0}}) > '${{1}}'"},
                new { Query = "${0} ged '${1}'", SQL = $"CONVERT(DATE, {tabela}${{0}}) >= '${{1}}'"},
                new { Query = "${0} ltd '${1}'", SQL = $"CONVERT(DATE, {tabela}${{0}}) < '${{1}}'"},
                new { Query = "${0} led '${1}'", SQL = $"CONVERT(DATE, {tabela}${{0}}) <= '${{1}}'"},
            };

            if (string.IsNullOrEmpty(filtro))
                return null;

            List<string> filtros = Regex.Split(filtro, "\\s{1,}and\\s{1,}|\\s{1,}AND\\s{1,}|\\s{1,}or\\s{1,}|\\s{1,}OR\\s{1,}").Select(x => x.Trim()).ToList();
            List<string> operadors = filtros.Count > 1 ? Regex.Matches(filtro, "\\s{1,}and\\s{1,}|\\s{1,}AND\\s{1,}|\\s{1,}or\\s{1,}|\\s{1,}OR\\s{1,}").Select(x => x.Value.Trim().ToUpper()).ToList() : new List<string>() { "" };
            int indice = 0;

            foreach (string item in filtros)
            {
                //string separacao = 
                string resultado = null;
                string filtroInterno = item;
                string operadorNegacao = Regex.Match(filtroInterno, "^\\s{0,}not\\s{1,}").Value.Trim().ToUpper();

                for (int i = 0; i < comandos.Length; i++)
                {
                    var comandoQuery = comandos[i].Query;
                    var comandoSQL = comandos[i].SQL;
                    var comandoReg = comandoQuery;

                    comandoReg = Regex.Replace(comandoReg, @"([()])", @"\$1");
                    comandoReg = Regex.Replace(comandoReg, @",", @"\s{0,},\s{0,}");
                    comandoReg = Regex.Replace(comandoReg, @"\$\{(\d)\}", @"(?<param_$1>.{0,})");
                    comandoReg = $"^{comandoReg}$";

                    filtroInterno = Regex.Replace(filtroInterno, @"^\s{0,}not\s{1,}", @"");

                    var regex = new Regex(comandoReg);
                    var match = regex.Match(filtroInterno);

                    if (match.Success)
                    {
                        var comandoSQLReg = Regex.Replace(comandoSQL, @"\$\{(\d)\}", @"param_$1");
                        bool parenteses = false;
                        resultado = comandoSQLReg;

                        foreach (Group grupo in match.Groups)
                        {
                            if (grupo.Name == grupo.Index.ToString())
                            {
                                if (grupo.Value.Substring(0, 1) == "!")
                                    resultado = $"({resultado}";
                                else if (grupo.Value.Substring(grupo.Value.Length - 1, 1) == "!")
                                    parenteses = true;

                                continue;
                            }

                            var valor = grupo.Value != null ? grupo.Value.Replace("'", "''") : null;
                            resultado = resultado.Replace(grupo.Name, valor);

                            if (parenteses)
                            {
                                parenteses = false;
                                resultado += ")";
                            }
                        }

                        break;
                    }
                }

                if (!string.IsNullOrEmpty(resultado))
                {
                    string operador = indice < operadors.Count ? operadors[indice] : "";
                    query += $"{operadorNegacao} {resultado} {operador}";
                }
                else if (!string.IsNullOrEmpty(filtroInterno))
                {
                    throw new ArgumentException($"O filtro \"{filtroInterno}\" não corresponde a nenhuma sintaxe de filtro valida.");
                }
                indice++;
            }

            if (!string.IsNullOrEmpty(query))
            {
                string ver = FormularFiltroOr(query);
                query = $"AND ({query})";
            }
            else if (!string.IsNullOrEmpty(filtro))
            {
                throw new ArgumentException("O filtro informado não corresponde a nenhuma sintaxe de filtro valida.");
            }


            return query;
        }

        public static string FormularFiltroOr(string filtro)
        {
            string newFiltro = String.Join("", Regex.Split(filtro, "\\s{1,}and\\s{1,}|\\s{1,}AND\\s{1,}").Select(x => x.Trim()).ToList());
            List<string> filtros = Regex.Split(filtro, "\\S{1,}\\s{1,}or|\\S{1,}\\s{1,}OR").Select(x => x.Trim()).ToList();
            List<string> filtross = Regex.Split(newFiltro, "\\S{1,}?or|\\S{1,}?OR").Select(x => x.Trim()).ToList();

            return filtro;
        }
    }
}