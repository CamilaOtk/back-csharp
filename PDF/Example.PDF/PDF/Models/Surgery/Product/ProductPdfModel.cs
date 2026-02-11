using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Example.PDF.PDF.Models.Surgery.Product
{
    public class ProductPdfModel
    {
        [Display(Name = "Nome")]
        public string Name { get; set; }

        [Display(Name = "SKU")]
        public string Sku { get; set; }

        [Display(Name = "Quantidade")]
        public int Quantity { get; set; }

        [Display(Name = "Preço")]
        public decimal Price { get; set; }
    }
}
