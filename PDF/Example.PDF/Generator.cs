using Example.Domain.Core.Interfaces.Services.Aws;
using Example.PDF.Middlewares.PDF;
using Example.PDF.PDF;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;

namespace Example.PDF
{
    public class Generator<IGenerate>
    {
        public Stream GenerateStream(IGenerate generate, IBuckets3AWS buckets3AWS, string urlStringHtml, string nameFile)
        {
            var file = buckets3AWS.Download(buckets3AWS.GetKeyFile(urlStringHtml));
            //var file = buckets3AWS.DownloadFileBucketS3FromFilePath(buckets3AWS.GetKeyFile(urlStringHtml));

            string html = new StreamReader(file).ReadToEnd();

            var a2pClient = new Api2Pdf("...");

            html = Map.Properties(generate, html);

            foreach (var item in generate.GetType().GetProperties())
            {
                try
                {
                    var array = (IEnumerable<dynamic>)(item.GetValue(generate) as IEnumerable);
                    if (array != null)
                        html = Map.PropertiesTypeList(generate, array, item.Name, html);
                }
                catch
                {
                    //ignore
                }
            }

            //Chrome - HTML to PDF
            Api2PdfResult result = a2pClient.Chrome.HtmlToPdf(new ChromeHtmlToPdfRequest
            {
                Html = html,
                FileName = nameFile,
                Inline = true,
                Options = new ChromeHtmlToPdfOptions
                {
                    FooterTemplate = "<div class=\"page-footer\" style=\"width:100%; text-align:center; font-size:10px;\"><div>Página <span class=\"pageNumber\"></span> de <span class=\"totalPages\"></span></div></div>",
                    DisplayHeaderFooter = true,
                    Landscape = false
                }
            });

            return new MemoryStream(result.GetFileBytes());
        }
    }
}
