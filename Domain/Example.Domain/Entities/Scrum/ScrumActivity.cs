using Example.Domain.Entities.Base;
using System;

namespace Example.Domain.Entities.Scrum
{
    public class ScrumActivity : BaseEntity
    {
        public Guid Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public Guid CardId { get; set; }
        public Guid MemberId { get; set; }

        public string Type { get; set; } = null!;
        public string? Message { get; set; }

        public ScrumCard Card { get; set; } = null!;
        public ScrumMember Member { get; set; } = null!;


    }
}
