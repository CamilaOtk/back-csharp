using Example.Domain.Entities.Base;
using System.ComponentModel;

namespace Example.Domain.Entities
{
    public class ActionEmail : BaseEntity
    {
        [Description("ColumnTable=Nome;")]
        public string Name { get; set; }
    }
}
