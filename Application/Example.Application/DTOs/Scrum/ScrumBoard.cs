using System;
using System.Collections.Generic;

namespace Example.Application.DTOs.Scrum
{
    public class ScrumBoardDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public string? Icon { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public DateTime? LastActivity { get; set; }

        public bool Subscribed { get; set; }
        public bool CardCoverImages { get; set; }

        // Navigation
        public ICollection<ScrumListDto> Lists { get; set; } = new List<ScrumListDto>();
        public ICollection<ScrumLabelDto> Labels { get; set; } = new List<ScrumLabelDto>();
        public ICollection<ScrumCardDto> Cards { get; set; } = new List<ScrumCardDto>();
        public ICollection<ScrumBoardMemberDto> BoardMembers { get; set; } = new List<ScrumBoardMemberDto>();

        public object AsHash()
        {
            return new
            {
                Id,
                Title,
                CreatedAt,
                UpdatedAt,
                Description,
                Icon,
                LastActivity,
                Subscribed,
                CardCoverImages,
                Lists,
                Labels,
                Cards,
                BoardMembers
            };
        }
    }
}
