using Example.Domain.Core.Interfaces.Repositories;
using Example.Domain.Core.Interfaces.Services;
using Example.Domain.Core.Interfaces.Services.Aws;
using Example.Domain.Entities;
using Example.Domain.Services.Base;
using Example.Infrastruture.Notification;
using System;
using System.IO;
using System.Threading.Tasks;

namespace Example.Domain.Services
{
    public class HtmlPDFService : BaseService<HtmlPDF>, IHtmlPDFService
    {

        private readonly IHtmlPDFRepository htmlPDFRepository;

        public HtmlPDFService(IHtmlPDFRepository baseRepository) : base(baseRepository)
        {
            htmlPDFRepository = baseRepository;
        }

        public virtual async Task<HtmlPDF> InsertHtml(Stream file, string contentType, int id, string name, IBuckets3AWS buckets3AWS)
        {
            var response = await buckets3AWS.uploadStreamToS3Async(file, contentType, "html", $"{name}.html");
            if (response == string.Empty)
            {
                Runtime.AddNotification(new Notification(Guid.NewGuid(), "URL do arquivo não recuperada! (AWS S3 BUCKET)", "500"));
                return null;
            }
            else
                return await htmlPDFRepository.UploadHtml(id, response);
        }

    }
}
