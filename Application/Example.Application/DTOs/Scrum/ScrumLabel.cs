using System;
using System.Collections.Generic;

namespace Example.Application.DTOs.Scrum
{
    public class ScrumLabelDto
    {
        public Guid Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public Guid BoardId { get; set; }
        public string Title { get; set; } = null!;

        public ScrumBoardDto Board { get; set; } = null!;
        public ICollection<ScrumCardLabelDto> CardLabels { get; set; } = new List<ScrumCardLabelDto>();

        public object AsHash()
        {
            return new
            {
                Id,
                CreatedAt,
                UpdatedAt,
                BoardId,
                Title,
                Board,
                CardLabels
            };
        }
    }
}
