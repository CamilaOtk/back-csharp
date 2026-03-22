using Example.Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Example.Domain.Entities
{
    public class Email : BaseEntity
    {
        [Description("ColumnTable=Id;")]
        public int Id { get; set; }

        [Description("ColumnTable=Nome;")]
        public string Name { get; set; }

        public IEnumerable<ActionEmail> ActionEmails { get; set; }
        public IEnumerable<EmailAction> EmailActions { get; set; }
    }
}
