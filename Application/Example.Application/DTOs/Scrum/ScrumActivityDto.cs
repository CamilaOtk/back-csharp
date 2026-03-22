using System;

namespace Example.Application.DTOs.Scrum
{
    public class ScrumActivityDto
    {
        public Guid Id { get; set; }

        public Guid CardId { get; set; }
        public Guid MemberId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public string Type { get; set; } = null!;
        public string? Message { get; set; }

        public ScrumCardDto Card { get; set; } = null!;
        public ScrumMemberDto Member { get; set; } = null!;

        public object AsHash()
        {
            return new
            {
                Id,
                CreatedAt,
                UpdatedAt,
                CardId,
                MemberId,
                Type,
                Message,
                Card,
                Member
            };
        }
    }
}
