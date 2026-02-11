using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Example.PDF.PDF.Models.Surgery.Classification
{
    public class Classification
    {
        [Display(Name = "Nome")]
        public string Name { get; set; }
        [Display(Name = "Número")]
        public int Number { get; set; }
        [Display(Name = "Imagem")]
        public string Image { get; set; }
        [Display(Name = "Descrição")]
        public string Description { get; set; }
    }
}
