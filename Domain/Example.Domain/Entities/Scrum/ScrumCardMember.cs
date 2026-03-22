using Example.Domain.Entities.Base;
using System;
using System.Reflection.Emit;

namespace Example.Domain.Entities.Scrum
{
    public class ScrumCardMember : BaseEntity
    {
        public Guid CardId { get; set; }
        public Guid MemberId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public ScrumCard Card { get; set; } = null!;
        public ScrumMember Member { get; set; } = null!;

    }
}
