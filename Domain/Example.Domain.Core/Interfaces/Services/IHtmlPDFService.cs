using Example.Domain.Core.Interfaces.Services.Aws;
using Example.Domain.Core.Interfaces.Services.Base;
using Example.Domain.Entities;
using System.IO;
using System.Threading.Tasks;

namespace Example.Domain.Core.Interfaces.Services
{
    public interface IHtmlPDFService : IBaseService<HtmlPDF>
    {
        Task<HtmlPDF> InsertHtml(Stream file, string contentType, int id, string name, IBuckets3AWS buckets3AWS);
    }
}
