using Amazon.DynamoDBv2.Model;
using Example.Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Mail;
using System.Reflection.Emit;

namespace Example.Domain.Entities.Scrum
{
    public class ScrumCard : BaseEntity
    {
        public Guid Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public Guid BoardId { get; set; }
        public Guid ListId { get; set; }

        public string Title { get; set; } = null!;
        public string? Description { get; set; }

        public DateTime? DueDate { get; set; }
        public Guid? AttachmentCoverId { get; set; }

        public bool Subscribed { get; set; }
        public int Position { get; set; }

        // Navigation
        public ScrumBoard Board { get; set; } = null!;
        public ScrumList List { get; set; } = null!;
        public ICollection<ScrumAttachment> Attachments { get; set; } = new List<ScrumAttachment>();
        public ICollection<ScrumChecklist> Checklists { get; set; } = new List<ScrumChecklist>();
        public ICollection<ScrumActivity> Activities { get; set; } = new List<ScrumActivity>();
        public ICollection<ScrumCardMember> CardMembers { get; set; } = new List<ScrumCardMember>();
        public ICollection<ScrumCardLabel> CardLabels { get; set; } = new List<ScrumCardLabel>();

    }
}
