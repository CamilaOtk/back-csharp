using System;
using System.Collections.Generic;

namespace Example.Application.DTOs.Scrum
{
    public class ScrumCardDto
    {
        public Guid Id { get; set; }

        public Guid BoardId { get; set; }
        public Guid ListId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public string Title { get; set; } = null!;
        public string? Description { get; set; }

        public DateTime? DueDate { get; set; }
        public Guid? AttachmentCoverId { get; set; }

        public bool Subscribed { get; set; }
        public int Position { get; set; }

        // Navigation
        public ScrumBoardDto Board { get; set; } = null!;
        public ScrumListDto List { get; set; } = null!;
        public ICollection<ScrumAttachmentDto> Attachments { get; set; } = new List<ScrumAttachmentDto>();
        public ICollection<ScrumChecklistDto> Checklists { get; set; } = new List<ScrumChecklistDto>();
        public ICollection<ScrumActivityDto> Activities { get; set; } = new List<ScrumActivityDto>();
        public ICollection<ScrumCardMemberDto> CardMembers { get; set; } = new List<ScrumCardMemberDto>();
        public ICollection<ScrumCardLabelDto> CardLabels { get; set; } = new List<ScrumCardLabelDto>();

        public object AsHash()
        {
            return new
            {
                Id,
                CreatedAt,
                UpdatedAt,
                BoardId,
                ListId,
                Title,
                Description,
                DueDate,
                AttachmentCoverId,
                Subscribed,
                Position,
                Board,
                List,
                Attachments,
                Checklists,
                Activities,
                CardMembers,
                CardLabels
            };
        }
    }
}
