using System;
using System.Collections.Generic;

namespace Example.Application.DTOs.Scrum
{
    public class ScrumMemberDto
    {
        public Guid Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public string Name { get; set; } = null!;
        public string? Avatar { get; set; }
        public string? Class { get; set; }

        public ICollection<ScrumBoardMemberDto> BoardMembers { get; set; } = new List<ScrumBoardMemberDto>();
        public ICollection<ScrumCardMemberDto> CardMembers { get; set; } = new List<ScrumCardMemberDto>();
        public ICollection<ScrumActivityDto> Activities { get; set; } = new List<ScrumActivityDto>();

        public object AsHash()
        {
            return new
            {
                Id,
                Name,
                CreatedAt,
                UpdatedAt,
                Avatar,
                Class,
                BoardMembers,
                CardMembers,
                Activities
            };
        }
    }
}
