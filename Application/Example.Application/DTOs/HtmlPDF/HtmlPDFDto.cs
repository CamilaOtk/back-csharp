using Example.Domain.Attributes;
using System.ComponentModel.DataAnnotations;

namespace Example.Application.DTOs.HtmlPDF
{
    public class HtmlPDFDto : Base.BaseDto
    {
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(100)]
        public string Description { get; set; }

        [StringLength(500)]
        [CustomSwaggerIgnore]
        public string UrlHtml { get; set; }

        public override object AsHash()
        {
            return new
            {
                Id,
                Name,
                Description,
                UrlHtml,
                LastChange,
                RegistrationDate
            };
        }

        public enum TypeLayout
        {
            Article = 1,
            Surgery = 2,
        }
    }
}
