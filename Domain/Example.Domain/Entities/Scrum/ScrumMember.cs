using Example.Domain.Entities.Base;
using System;
using System.Collections.Generic;

namespace Example.Domain.Entities.Scrum
{
    public class ScrumMember : BaseEntity
    {
        public Guid Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public string Name { get; set; } = null!;
        public string? Avatar { get; set; }
        public string? Class { get; set; }

        public ICollection<ScrumBoardMember> BoardMembers { get; set; } = new List<ScrumBoardMember>();
        public ICollection<ScrumCardMember> CardMembers { get; set; } = new List<ScrumCardMember>();
        public ICollection<ScrumActivity> Activities { get; set; } = new List<ScrumActivity>();
    }
}
