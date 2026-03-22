using System;

namespace Example.Application.DTOs.Scrum
{
    public class ScrumCardLabelDto
    {
        public Guid CardId { get; set; }
        public Guid LabelId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public ScrumCardDto Card { get; set; } = null!;
        public ScrumLabelDto Label { get; set; } = null!;

        public object AsHash()
        {
            return new
            {
                CardId,
                LabelId,
                CreatedAt,
                UpdatedAt,
                Card,
                Label
            };
        }
    }
}
