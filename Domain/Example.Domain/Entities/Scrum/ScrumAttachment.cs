using Example.Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace Example.Domain.Entities.Scrum
{
    public class ScrumAttachment : BaseEntity
    {
        public Guid Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public Guid CardId { get; set; }

        public string Filename { get; set; } = null!;
        public string Url { get; set; } = null!;

        public ScrumCard Card { get; set; } = null!;
    }
}
