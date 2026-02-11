using Example.Application.DTOs.HtmlPDF;
using Example.Application.Interfaces.Base;
using Example.Domain.Core.Interfaces.Services.Aws;
using System.IO;
using System.Threading.Tasks;

namespace Example.Application.Interfaces
{
    public interface IHtmlPDFApplication : IBaseApplication<HtmlPDFDto>
    {
        Task<HtmlPDFDto> InsertHtml(Stream file, string contentType, int id, IBuckets3AWS buckets3AWS);
        Task<string> Generator(GeneratorPDF generatorPDF, IBuckets3AWS buckets3AWS);
    }
}
