using System;

namespace Example.Application.DTOs.Scrum
{
    public class ScrumCardMemberDto
    {
        public Guid CardId { get; set; }
        public Guid MemberId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public ScrumCardDto Card { get; set; } = null!;
        public ScrumMemberDto Member { get; set; } = null!;

        public object AsHash()
        {
            return new
            {
                CardId,
                MemberId,
                CreatedAt,
                UpdatedAt,
                Card,
                Member
            };
        }
    }
}
