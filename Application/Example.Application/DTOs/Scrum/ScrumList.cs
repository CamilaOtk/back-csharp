using System;
using System.Collections.Generic;

namespace Example.Application.DTOs.Scrum
{
    public class ScrumListDto
    {
        public Guid Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public Guid BoardId { get; set; }
        public string Title { get; set; } = null!;
        public int Position { get; set; }

        // Navigation
        public ScrumBoardDto Board { get; set; } = null!;
        public ICollection<ScrumCardDto> Cards { get; set; } = new List<ScrumCardDto>();

        public object AsHash()
        {
            return new
            {
                Id,
                CreatedAt,
                UpdatedAt,
                BoardId,
                Title,
                Position,
                Board,
                Cards
            };
        }
    }
}
