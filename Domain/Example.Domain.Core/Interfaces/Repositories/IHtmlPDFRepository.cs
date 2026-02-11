using Example.Domain.Core.Interfaces.Repositories.Base;
using Example.Domain.Entities;
using System.Threading.Tasks;

namespace Example.Domain.Core.Interfaces.Repositories
{
    public interface IHtmlPDFRepository : IBaseRepository<HtmlPDF>
    {
        Task<HtmlPDF> UploadHtml(int id, string url);
    }
}
