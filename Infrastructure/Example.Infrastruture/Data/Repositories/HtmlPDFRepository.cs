using Dapper;
using Example.Domain.Core.Interfaces.Repositories;
using Example.Domain.Entities;
using Example.Infrastructure.Helper.Interfaces.Helper;
using Example.Infrastruture.Data.Repositories.Base;
using System.Threading.Tasks;

namespace Example.Infrastruture.Data.Repositories
{
    public class HtmlPDFRepository : BaseRepository<HtmlPDF>, IHtmlPDFRepository
    {
        public HtmlPDFRepository(IConnectionFactory connectionFactory) : base("tb_Html_PDF", connectionFactory)
        {
        }

        public async Task<HtmlPDF> UploadHtml(int id, string url)
        {
            using (var cn = await connectionFactory.OpenConnectionAsync())
            {
                await cn.QueryAsync("UPDATE " + tableName + " SET UrlHtml = @url WHERE Id = @id", new { url, id });
                return await GetById(id);
            }
        }
    }
}
