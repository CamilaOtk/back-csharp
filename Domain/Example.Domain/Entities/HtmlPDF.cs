using Example.Domain.Entities.Base;
using System.ComponentModel;

namespace Example.Domain.Entities
{
    public class HtmlPDF : BaseEntity
    {
        [Description("ColumnTable=Nome;")]
        public string Name { get; set; }

        [Description("ColumnTable=Descricao;")]
        public string Description { get; set; }

        [Description("ColumnTable=UrlHtml;")]
        public string UrlHtml { get; set; }
    }
}
