using Example.Application.DTOs.Base;
using System;
using System.ComponentModel.DataAnnotations;

namespace Example.Application.DTOs.Contatos
{
    internal class ContatosDto : BaseDto
    {
        [Required]
        [StringLength(150)]
        public string Nome { get; set; }

        [StringLength(100)]
        public string Etiqueta { get; set; }

        [StringLength(150)]
        public string Titulo { get; set; }

        [StringLength(150)]
        public string Empresa { get; set; }

        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; }

        [StringLength(100)]
        public string RotuloEmail { get; set; }

        [StringLength(20)]
        public string Telefone { get; set; }

        [StringLength(100)]
        public string TelefoneRotulo { get; set; }

        [StringLength(255)]
        public string Endereco { get; set; }

        public DateTime? Aniversario { get; set; }

        public string Notas { get; set; }

        public override object AsHash()
        {
            return new
            {
                Id,
                Nome,
                Etiqueta,
                Titulo,
                Empresa,
                Email,
                RotuloEmail,
                Telefone,
                TelefoneRotulo,
                Endereco,
                Aniversario,
                Notas,
                LastChange,
                RegistrationDate
            };
        }
    }
}
