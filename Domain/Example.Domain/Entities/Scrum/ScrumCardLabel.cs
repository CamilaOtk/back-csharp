using Example.Domain.Entities.Base;
using System;
using System.Reflection.Emit;

namespace Example.Domain.Entities.Scrum
{
    public class ScrumCardLabel : BaseEntity
    {
        public Guid CardId { get; set; }
        public Guid LabelId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public ScrumCard Card { get; set; } = null!;
        public ScrumLabel Label { get; set; } = null!;
    }
}
