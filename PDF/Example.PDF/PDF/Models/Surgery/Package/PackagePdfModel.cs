using System.ComponentModel.DataAnnotations;

namespace Example.PDF.PDF.Models.Surgery.Package
{
    public class PackagePdfModel
    {
        [Display(Name = "Nome")]
        public string Name { get; set; }

        [Display(Name = "SKU")]
        public string Sku { get; set; }

        [Display(Name = "Quantidade")]
        public int Quantity { get; set; }
    }
}
