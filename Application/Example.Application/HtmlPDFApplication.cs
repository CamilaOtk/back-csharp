using Example.Application.DTOs.HtmlPDF;
using Example.Application.Interfaces;
using Example.Application.Interfaces.Mapper;
using Example.Domain.Core.Interfaces.Services;
using Example.Domain.Core.Interfaces.Services.Aws;
using Example.Domain.Entities.Interfaces.Entities;
using Example.Infrastruture.Notification;
using Example.PDF;
using Example.PDF.PDF.Models.Article;
using Example.PDF.PDF.Models.Surgery;
using Example.PDF.PDF.Models.Surgery.Package;
using Example.PDF.PDF.Models.Surgery.Product;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Example.Application
{
    public class HtmlPDFApplication : IHtmlPDFApplication
    {
        private readonly IHtmlPDFService service;
        private readonly IHtmlPDFMapper mapper;
        //private readonly IArticleMapper mapperArticle;
        //private readonly ISurgeryMapper mapperSurgery;
        //private readonly IArticleApplication articleApplication;
        //private readonly ISurgeryApplication surgeryApplication;
        public HtmlPDFApplication(IHtmlPDFService service, IHtmlPDFMapper mapper)
        {
            this.mapper = mapper;
            this.service = service;
        }

        public async Task<HtmlPDFDto> Add(HtmlPDFDto obj)
        {
            obj.RegistrationDate = DateTime.UtcNow;
            obj.LastChange = DateTime.UtcNow;

            return mapper.MapperEntityToDto(await service.Add(mapper.MapperDtoToEntity(obj)));
        }

        public async Task<QueryFiltros<HtmlPDFDto>> Get(int page = 1, int perPage = 10, string filter = null, bool desc = true)
        {
            var count = await service.Count(filter);
            return new QueryFiltros<HtmlPDFDto>()
            {
                Index = page,
                Total = count,
                Pages = (int)Math.Ceiling((decimal)count / perPage),
                PerPage = perPage,
                Dados = mapper.MapperList(await service.Get(page, perPage, filter, desc))
            };
        }

        public async Task<HtmlPDFDto> GetById(int id)
        {
            return mapper.MapperEntityToDto(await service.GetById(id));
        }

        public void Remove(int id)
        {
            var data = GetById(id);

            if (data == null)
                Runtime.AddNotification(new Notification(Guid.NewGuid(), "Registro não encontrado", "400"));
            else
                service.Remove(id);
        }

        public Task Update(HtmlPDFDto obj)
        {
            throw new NotImplementedException();
        }

        public async Task<HtmlPDFDto> InsertHtml(Stream file, string contentType, int id, IBuckets3AWS buckets3AWS)
        {
            HtmlPDFDto html = await GetById(id);
            if (html == null || file.Length == 0)
                return null;

            html = mapper.MapperEntityToDto(await service.InsertHtml(file, contentType, id, html.Name, buckets3AWS));
            return html;
        }
        public async Task<string> Generator(GeneratorPDF generatorPDF, IBuckets3AWS buckets3AWS)
        {
            return "";
            //var htmls = await Get(1, 1, $"Nome eq '{generatorPDF.Type}'");

            //HtmlPDF html = htmls.Dados.AsEnumerable().FirstOrDefault();
            //if (html == null)
            //{
            //    Runtime.AddNotification(new Notification(Guid.NewGuid(), $"Layout do html não encontrado ({generatorPDF.Type})", "400"));
            //    return null;
            //}


            //switch (generatorPDF.Type)
            //{
            //    case HtmlPDF.TypeLayout.Article:
            //        Generator<ArticlePdfModel> generator = new Generator<ArticlePdfModel>();
            //        var article = mapperArticle.MapperDtoToEntity(await articleApplication.GetById(generatorPDF.Id));

            //        var stream = generator.GenerateStream(mapperArticle.MapperEntityToEntityPDF(article), buckets3AWS, html.UrlHtml, $"{generatorPDF.Type}.pdf");

            //        return await buckets3AWS.uploadStreamToS3Async(stream, "application/pdf", "article/pdf", $"{article.Id}.pdf");

            //    case HtmlPDF.TypeLayout.Surgery:
            //        Generator<SurgeryPdfModel> generatorSurgery = new Generator<SurgeryPdfModel>();
            //        SurgeryPdfModel surgeryPdf = new SurgeryPdfModel();
            //        var surgery = await surgeryApplication.GetByIdCompleteSingle(generatorPDF.Id);

            //        var arraySurgery = await surgeryApplication.GetByIdCompleteArray(generatorPDF.Id);

            //        surgery.Instrumentators = arraySurgery.Instrumentators;
            //        surgery.Notes = arraySurgery.Notes;
            //        IEnumerable<ProductPdfModel> listProd = arraySurgery.Products.Select(prod =>
            //            new ProductPdfModel()
            //            {
            //                Name = prod.Name,
            //                Sku = prod.SKU,
            //                Price = prod.Price,
            //                Quantity = arraySurgery.SurgeryItems.FirstOrDefault(si => si.ProductId.Value == prod.Id)?.Quantity ?? 0,
            //            });
            //        surgery.Classifications = arraySurgery.Classifications;
            //        IEnumerable<PackagePdfModel> listPack = arraySurgery.Packages.Select(pack =>
            //            new PackagePdfModel()
            //            {
            //                Name = pack.Name,
            //                Sku = pack.Sku,
            //                Quantity = arraySurgery.SurgeryItems.FirstOrDefault(si => si.PackageId.Value == pack.Id)?.Quantity ?? 0,
            //            });
            //        surgery.Attachments = arraySurgery.Attachments;
            //        surgeryPdf = mapperSurgery.MapperEntityToEntityPDF(surgery);
            //        surgeryPdf.Products = listProd;
            //        surgeryPdf.Packages = listPack;
            //        var streamSurgery = generatorSurgery.GenerateStream(surgeryPdf, buckets3AWS, html.UrlHtml, $"{generatorPDF.Type}.pdf");

            //        return await buckets3AWS.uploadStreamToS3Async(streamSurgery, "application/pdf", "surgery/pdf", $"{surgery.Id}.pdf");

            //    default:
            //        Runtime.AddNotification(new Notification(Guid.NewGuid(), "Tipo de pdf não encontrado", "400"));
            //        return null;
            //}
        }
    }
}
