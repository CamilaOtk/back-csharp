using System;

namespace Example.Application.DTOs.Scrum
{
    public class ScrumChecklistItemDto
    {
        public Guid Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public Guid ChecklistId { get; set; }

        public string Content { get; set; } = null!;
        public bool IsCompleted { get; set; }
        public int Position { get; set; }

        public ScrumChecklistDto Checklist { get; set; } = null!;

        public object AsHash()
        {
            return new
            {
                Id,
                CreatedAt,
                UpdatedAt,
                ChecklistId,
                Content,
                IsCompleted,
                Position,
                Checklist
            };
        }
    }
}
