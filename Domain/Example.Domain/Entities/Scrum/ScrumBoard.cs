using Example.Domain.Entities.Base;
using System;
using System.Collections.Generic;

namespace Example.Domain.Entities.Scrum
{
    public class ScrumBoard : BaseEntity
    {
        public Guid Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public string? Icon { get; set; }

        public DateTime? LastActivity { get; set; }

        public bool Subscribed { get; set; }
        public bool CardCoverImages { get; set; }

        // Navigation
        public ICollection<ScrumList> Lists { get; set; } = new List<ScrumList>();
        public ICollection<ScrumLabel> Labels { get; set; } = new List<ScrumLabel>();
        public ICollection<ScrumCard> Cards { get; set; } = new List<ScrumCard>();
        public ICollection<ScrumBoardMember> BoardMembers { get; set; } = new List<ScrumBoardMember>();
    }
}
