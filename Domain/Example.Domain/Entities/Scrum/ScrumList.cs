using Amazon.DynamoDBv2.Model;
using Example.Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace Example.Domain.Entities.Scrum
{
    public class ScrumList : BaseEntity
    {
        public Guid Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public Guid BoardId { get; set; }
        public string Title { get; set; } = null!;
        public int Position { get; set; }

        // Navigation
        public ScrumBoard Board { get; set; } = null!;
        public ICollection<ScrumCard> Cards { get; set; } = new List<ScrumCard>();
    }
}
