using System;

namespace Example.Application.DTOs.Scrum
{
    public class ScrumAttachmentDto
    {
        public Guid Id { get; set; }

        public Guid CardId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public string Filename { get; set; } = null!;
        public string Url { get; set; } = null!;

        public ScrumCardDto Card { get; set; } = null!;

        public object AsHash()
        {
            return new
            {
                Id,
                CreatedAt,
                UpdatedAt,
                CardId,
                Filename,
                Url,
                Card
            };
        }
    }
}
