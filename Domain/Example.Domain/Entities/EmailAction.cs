using Example.Domain.Entities.Base;
using System;
using System.ComponentModel;

namespace Example.Domain.Entities
{
    public class EmailAction : BaseEntity
    {
        [Description("ColumnTable=EmailId;")]
        public int EmailId { get; set; }

        [Description("ColumnTable=AcaoId;")]
        public int ActionId { get; set; }

    }
}
