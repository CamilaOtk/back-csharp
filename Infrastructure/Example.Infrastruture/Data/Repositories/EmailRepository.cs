using Dapper;
using Example.Domain.Core.Interfaces.Repositories;
using Example.Domain.Entities;
using Example.Infrastructure.Helper.Interfaces.Helper;
using Example.Infrastruture.Data.Repositories.Base;
using Example.Infrastruture.Data.Repositories.Helper;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Example.Infrastruture.Data.Repositories
{
    public class EmailRepository : BaseRepository<Email>, IEmailRepository
    {
        public EmailRepository(IConnectionFactory connectionFactory) : base("tb_Email", connectionFactory)
        {

        }

        public override async Task<IEnumerable<Email>> Get(int page, int perPage, string filtro, bool desc)
        {
            var sqlPaginacao = RecuperarPaginacao(page, perPage, out int? offset);
            var sqlFiltro = RecuperarFiltros(filtro);

            string ordem = desc ? "desc" : "asc";

            string sqlGet = $@"SELECT DISTINCT * FROM {tableName} E
                       LEFT JOIN tb_AcoesEmail AE on AE.EmailId = E.Id
                       LEFT JOIN tb_Acoes A ON AE.AcaoId = A.Id
                       WHERE 1=1 AND E.Excluido = 0 {sqlFiltro ?? string.Empty}";

            var sql = $@"{sqlGet.Replace("*", "E.*") + $@"ORDER BY E.Id {ordem}
                       {sqlPaginacao ?? string.Empty}"}
                        {sqlGet.Replace("*", "AE.*, A.*")}";

            using (var cn = await connectionFactory.OpenConnectionAsync())
            {
                var retorno = await cn.QueryMultipleAsync(sql, new
                {
                    offset,
                    perPage
                });

                List<Email> emails = retorno.Read().Select(MappingToObject<Email>).ToList();

                retorno.Read<EmailAction, ActionEmail, EmailAction>((ea, a) =>
                {
                    var email = emails.Find(_em => _em.Id == ea.EmailId);
                    if (email != null)
                    {
                        email.ActionEmails = email.ActionEmails ?? new List<ActionEmail>();
                        email.EmailActions = email.EmailActions ?? new List<EmailAction>();

                        if (a != null)
                            email.ActionEmails.AsList().Add(a);
                        if (ea != null)
                            email.EmailActions.AsList().Add(ea);
                    }

                    return ea;
                }, splitOn: "Id");

                emails.ForEach(email =>
                {
                    if (email.ActionEmails != null)
                        email.ActionEmails = email.ActionEmails?.DistinctBy("Id");
                    if (email.EmailActions != null)
                        email.EmailActions = email.EmailActions?.DistinctBy("Id");
                });

                return emails;
            }
        }
    }
}
