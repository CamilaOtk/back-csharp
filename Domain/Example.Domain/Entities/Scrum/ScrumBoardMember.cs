using Amazon.DynamoDBv2.Model;
using Example.Domain.Entities.Base;
using System;
using System.Reflection.Emit;

namespace Example.Domain.Entities.Scrum
{
    public class ScrumBoardMember : BaseEntity
    {
        public Guid BoardId { get; set; }
        public Guid MemberId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public ScrumBoard Board { get; set; } = null!;
        public ScrumMember Member { get; set; } = null!;
    }
}
