using Amazon.DynamoDBv2.Model;
using Example.Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace Example.Domain.Entities.Scrum
{
    public class ScrumLabel : BaseEntity
    {
        public Guid Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public Guid BoardId { get; set; }
        public string Title { get; set; } = null!;

        public ScrumBoard Board { get; set; } = null!;
        public ICollection<ScrumCardLabel> CardLabels { get; set; } = new List<ScrumCardLabel>();
    }
}
