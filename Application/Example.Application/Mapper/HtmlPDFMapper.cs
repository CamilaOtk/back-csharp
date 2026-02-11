using Example.Application.DTOs.HtmlPDF;
using Example.Application.Interfaces.Mapper;
using Example.Application.Mapper.Base;
using Example.Domain.Entities;

namespace Example.Application.Mapper
{
    public class HtmlPDFMapper : BaseMapper<HtmlPDF, HtmlPDFDto>, IHtmlPDFMapper
    {
    }
}
