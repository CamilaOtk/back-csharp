using Amazon.DynamoDBv2.DataModel;
using Example.Domain.Entities.Base;
using System;
using System.ComponentModel;

namespace Example.Domain.Entities
{
    public class User : BaseEntity
    {
        [Description("ColumnTable=Nome;")]
        public string Name { get; set; }

        [Description("ColumnTable=Cpf;")]
        public string Cpf { get; set; }

        [Description("ColumnTable=Status;")]
        public bool Status { get; set; }

        [Description("ColumnTable=Sobrenome;")]
        public string LastName { get; set; }

        [Description("ColumnTable=Telefone;")]
        public string Phone { get; set; }

        [Description("ColumnTable=Foto;")]
        public string PhotoUser { get; set; }

        [Description("ColumnTable=TipoId;")]
        public int CodeTypeUser { get; set; }

        [Description("ColumnTable=Email;")]
        public string Email { get; set; }

        [Description("ColumnTable=Senha;")]
        public string Password { get; set; }

        [Description("ColumnTable=DataNascimento;")]
        public DateTime BirthDate { get; set; }
    }
}
