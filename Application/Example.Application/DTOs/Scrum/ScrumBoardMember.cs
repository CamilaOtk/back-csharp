using Amazon.DynamoDBv2.Model;
using Example.Domain.Entities.Base;
using System;
using System.Reflection.Emit;

namespace Example.Application.DTOs.Scrum
{
    public class ScrumBoardMemberDto
    {
        public Guid BoardId { get; set; }
        public Guid MemberId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public ScrumBoardDto Board { get; set; } = null!;
        public ScrumMemberDto Member { get; set; } = null!;

        public object AsHash()
        {
            return new
            {
                BoardId,
                MemberId,
                CreatedAt,
                UpdatedAt,
                Board,
                Member
            };
        }
    }
}
