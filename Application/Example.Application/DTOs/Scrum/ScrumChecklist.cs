using System;
using System.Collections.Generic;

namespace Example.Application.DTOs.Scrum
{
    public class ScrumChecklistDto
    {
        public Guid Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public Guid CardId { get; set; }
        public string Title { get; set; } = null!;

        public ScrumCardDto Card { get; set; } = null!;
        public ICollection<ScrumChecklistItemDto> Items { get; set; } = new List<ScrumChecklistItemDto>();

        public object AsHash()
        {
            return new
            {
                Id,
                CreatedAt,
                UpdatedAt,
                CardId,
                Title,
                Card,
                Items
            }; 
        }
    }
}
