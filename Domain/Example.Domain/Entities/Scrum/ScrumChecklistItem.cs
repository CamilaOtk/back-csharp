using Example.Domain.Entities.Base;
using System;
using System.Reflection.Emit;

namespace Example.Domain.Entities.Scrum
{
    public class ScrumChecklistItem : BaseEntity
    {
        public Guid Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public Guid ChecklistId { get; set; }

        public string Content { get; set; } = null!;
        public bool IsCompleted { get; set; }
        public int Position { get; set; }

        public ScrumChecklist Checklist { get; set; } = null!;
    }
}
