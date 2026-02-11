using Dapper;
using Example.Domain.Core.Interfaces.Repositories.Base;
using Example.Infrastructure.Helper.Interfaces.Helper;
using Example.Infrastruture.Data.Repositories.Helper;
using Example.Infrastruture.Notification;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Dynamic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Example.Infrastruture.Data.Repositories.Base
{
    public abstract class BaseRepository<TRequest> : IBaseRepository<TRequest> where TRequest : class, new()
    {
        public readonly string tableName;
        public readonly IConnectionFactory connectionFactory;

        public BaseRepository(string tableName, IConnectionFactory connectionFactory)
        {
            this.connectionFactory = connectionFactory;
            this.tableName = tableName;
        }

        public virtual async Task<TRequest> GetById(int id)
        {
            using (var cn = await connectionFactory.OpenConnectionAsync())
            {
                return (await cn.QueryAsync("SELECT * FROM " + tableName + " WHERE Id = @Id AND Excluido = 0", new { Id = id }))
                       .Select(MappingToObject)
                       .SingleOrDefault();
            }
        }

        #region " CRUD "

        public virtual async Task<TRequest> Add(TRequest entity)
        {
            using (var cn = await connectionFactory.OpenConnectionAsync())
            {
                var parameters = MappingToTable(entity);

                var id = cn.Insert<int>(tableName, parameters);
                return await GetById(id);
            }
        }

        public virtual async Task Update(TRequest entity)
        {
            using (var cn = await connectionFactory.OpenConnectionAsync())
            {
                var parameters = MappingToTable(entity);
                cn.Update(tableName, parameters);
            }
        }

        public virtual async Task Remove(int id)
        {
            using (var cn = await connectionFactory.OpenConnectionAsync())
            {
                var sql = $"UPDATE {tableName} SET Excluido = 1 WHERE Id = @Id";
                await cn.ExecuteAsync(sql, new { Id = id });
            }
        }

        #endregion

        public virtual async Task<IEnumerable<TRequest>> Get(int page, int perPage, string filtro, bool desc)
        {
            int offset = (page - 1) * perPage;
            var sqlFiltro = RecuperarFiltros(filtro);

            string ordem = desc ? "DESC" : "ASC";

            var sql = $@"
        SELECT *
        FROM {tableName}
        WHERE Excluido = 0
        {sqlFiltro ?? string.Empty}
        ORDER BY Id {ordem}
        LIMIT @perPage OFFSET @offset
    ";

            using (var cn = await connectionFactory.OpenConnectionAsync())
            {
                var retorno = await cn.QueryAsync(sql, new
                {
                    offset,
                    perPage
                });

                return retorno.Select(MappingToObject);
            }
        }

        public virtual async Task<int> Count(string filtro)
        {
            var sqlFiltro = RecuperarFiltros(filtro);

            var sql = $"SELECT COUNT(1) as qtd" +
                      $" FROM {tableName}" +
                      $" WHERE 1=1 AND Excluido = 0 {sqlFiltro ?? string.Empty}";

            using (var cn = await connectionFactory.OpenConnectionAsync())
            {
                //return (int)await cn.ExecuteScalarAsync(sql);
                return Convert.ToInt32(await cn.ExecuteScalarAsync(sql));
            }
        }


        #region " MAPPING "

        internal virtual object MappingToTable(TRequest item)
        {
            var DescriptionsPropertys = GetDescriptionsPropertys();

            dynamic newItem = new ExpandoObject();

            DescriptionsPropertys.ToList().ForEach(desc =>
            {
                ((IDictionary<string, object>)newItem)
                    .Add(desc.Key, item.GetType().GetProperty(desc.Value)
                    .GetValue(item));
            });

            return newItem;
        }

        public virtual TRequest MappingToObject(object table)
        {
            var dict = table as IDictionary<string, object>;
            var eo = new ExpandoObject();
            var eoColl = (ICollection<KeyValuePair<string, object>>)eo;

            var DescriptionsPropertys = GetDescriptionsPropertys();
            foreach (var kvp in dict)
            {
                var newValuePair = DescriptionsPropertys.FirstOrDefault(c => c.Key == kvp.Key).Value;
                if (newValuePair != null)
                    eoColl.Add(new KeyValuePair<string, object>(newValuePair, kvp.Value));
            }
            var entity = new TRequest();

            Mapper<TRequest>.Map(eo, entity);
            return entity;
        }

        public virtual string MappingAliasToStringObject<T>(string sufix, string table = "")
            where T : class, new()
        {
            return string.Join(", ", GetDescriptionsPropertys<T>()
                .Select(c => $"{(table != string.Empty ? $"{table}." : "")}{c.Key} AS {c.Key}{sufix}"));
        }

        public virtual string MappingAliasToDescriptionObject<T>(string table = "")
            where T : class, new()
        {
            return string.Join(", ", GetDescriptionsPropertys<T>()
                .OrderBy(c => c.Key != "Id").Select(c => $"{(table != string.Empty ? $"{table}." : "")}{c.Key} AS {c.Value}"));
        }

        public virtual T MappingAliasToObject<T>(object table, string sufix)
            where T : class, new()
        {
            var dict = table as IDictionary<string, object>;
            var eo = new ExpandoObject();
            var eoColl = (ICollection<KeyValuePair<string, object>>)eo;

            Dictionary<string, string> DescriptionsPropertys = new Dictionary<string, string>();
            GetDescriptionsPropertys<T>().ToList().ForEach(dP =>
            {
                DescriptionsPropertys.Add($"{dP.Key}{sufix}", dP.Value);
            });

            foreach (var kvp in dict)
            {
                var newValuePair = DescriptionsPropertys.FirstOrDefault(c => c.Key == kvp.Key).Value;
                if (newValuePair != null)
                    eoColl.Add(new KeyValuePair<string, object>(newValuePair, kvp.Value));
            }
            var entity = new T();

            if (eo.Any(s => s.Key == null || s.Key == "Id" && s.Value == null))
                return null;
            Mapper<T>.Map(eo, entity);
            return entity;
        }

        public virtual TGeneric MappingToObject<TGeneric>(object table)
            where TGeneric : class, new()
        {
            var dict = table as IDictionary<string, object>;
            var eo = new ExpandoObject();
            var eoColl = (ICollection<KeyValuePair<string, object>>)eo;

            var DescriptionsPropertys = GetDescriptionsPropertys<TGeneric>();
            foreach (var kvp in dict)
            {
                var newValuePair = DescriptionsPropertys.FirstOrDefault(c => c.Key == kvp.Key).Value;
                if (newValuePair != null)
                    eoColl.Add(new KeyValuePair<string, object>(newValuePair, kvp.Value));
            }
            var entity = new TGeneric();

            Mapper<TGeneric>.Map(eo, entity);
            return entity;
        }

        #endregion

        public Dictionary<string, string> GetDescriptionsPropertys()
        {
            Dictionary<string, string> keyValuePairs = new Dictionary<string, string>();

            typeof(TRequest).GetProperties().ToList().ToList().ForEach((prop) =>
              {
                  try
                  {
                      var description = ((DescriptionAttribute)prop.GetCustomAttributes
                        (typeof(DescriptionAttribute), true)[0]).Description;

                      if (description != null)
                          keyValuePairs.Add(description.Split(";")[0].Split("=")[1], prop.Name);
                  }
                  catch
                  {
                      // Ignore
                  }
              });

            return keyValuePairs;
        }

        public virtual Dictionary<string, string> GetDescriptionsPropertys<T>()
        {
            Dictionary<string, string> keyValuePairs = new Dictionary<string, string>();

            typeof(T).GetProperties().ToList().ToList().ForEach((prop) =>
            {
                try
                {
                    var description = ((DescriptionAttribute)prop.GetCustomAttributes
                      (typeof(DescriptionAttribute), true)[0]).Description;

                    if (description != null)
                        keyValuePairs.Add(description.Split(";")[0].Split("=")[1], prop.Name);
                }
                catch
                {
                    // Ignore
                }
            });

            return keyValuePairs;
        }

        #region Filtros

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
                new { Query = "${0} between ${1}, ${2}", SQL = $"{tabela}${{0}} BETWEEN ${{1}} AND ${{2}}"},
                new { Query = "${0} eq '${1}'", SQL = $"{tabela}${{0}} = '${{1}}'"},
                new { Query = "${0} ne '${1}'", SQL = $"{tabela}${{0}} <> '${{1}}'"},
                new { Query = "${0} is null", SQL = $"{tabela}${{0}} IS NULL"},
                new { Query = "${0} is not null", SQL = $"{tabela}${{0}} IS NOT NULL"},
                new { Query = "${0} gt '${1}'", SQL = $"CONVERT(NVARCHAR(MAX), {tabela}${{0}}) > '${{1}}'"},
                new { Query = "${0} gt '${1}'", SQL = $"{tabela}${{0}} > ${{1}}"},
                new { Query = "${0} ge '${1}'", SQL = $"CONVERT(NVARCHAR(MAX), {tabela}${{0}}) >= '${{1}}'"},
                new { Query = "${0} ge '${1}'", SQL = $"{tabela}${{0}} >= ${{1}}"},
                new { Query = "${0} lt '${1}'", SQL = $"CONVERT(NVARCHAR(MAX), {tabela}${{0}}) < '${{1}}'"},
                new { Query = "${0} lt '${1}'", SQL = $"{tabela}${{0}} < ${{1}}"},
                new { Query = "${0} le '${1}'", SQL = $"CONVERT(NVARCHAR(MAX), {tabela}${{0}}) <= '${{1}}'"},
                new { Query = "${0} le '${1}'", SQL = $"{tabela}${{0}} <= ${{1}}"},
                new { Query = "startswith(${0},'${1}')", SQL = $"{tabela}${{0}} LIKE '${{1}}%'"},
                new { Query = "substringof('${0}', ${1})", SQL = $"{tabela}${{1}} LIKE '%${{0}}%'"},
                new { Query = "endswith(${0},'${1}')", SQL = $"{tabela}${{0}} LIKE '%${{1}}'"}
            };

            if (string.IsNullOrEmpty(filtro) || filtro == "\"\"")
                return null;

            var filtros = Regex.Split(filtro, "\\s{1,}and\\s{1,}|\\s{1,}or\\s{1,}|\\s{1,}AND\\s{1,}|\\s{1,}OR\\s{1,}").Select(x => x.Trim()).ToList();
            var operadors = filtros.Count > 1 ? Regex.Matches(filtro, "\\s{1,}and\\s{1,}|\\s{1,}AND\\s{1,}|\\s{1,}or\\s{1,}|\\s{1,}OR\\s{1,}").Select(x => x.Value.Trim().ToUpper()).ToList() : new List<string>() { "" };
            int indice = 0;

            foreach (var item in filtros)
            {
                string resultado = null;
                var filtroInterno = item;
                var operadorNegacao = Regex.Match(filtroInterno, "^\\s{0,}not\\s{1,}").Value.Trim().ToUpper();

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
                        resultado = comandoSQLReg;
                        bool parenteses = false;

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

                            //var valor = grupo.Value != null ? grupo.Value.Replace("'", "''") : null;
                            var valor = grupo.Value != null ? grupo.Value : null;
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
                    Runtime.AddNotification(new Notification.Notification(Guid.NewGuid(), "FiltroNaoEncontrado", $"O filtro \"{filtroInterno}\" não corresponde a nenhuma sintaxe de filtro valida."));
                }
                indice++;
            }

            if (!string.IsNullOrEmpty(query))
            {
                query = $"AND ({query})";
            }
            else if (!string.IsNullOrEmpty(filtro))
            {
                Runtime.AddNotification(new Notification.Notification(Guid.NewGuid(), "FiltroNaoEncontrado", "O filtro informado não corresponde a nenhuma sintaxe de filtro valida."));
            }

            return query;
        }

        #endregion
    }
}