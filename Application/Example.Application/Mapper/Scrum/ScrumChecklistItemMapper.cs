using Example.Application.DTOs.Scrum;
using Example.Application.Interfaces.Mapper.Scrum;
using Example.Application.Mapper.Base;
using Example.Domain.Entities.Scrum;

namespace Example.Application.Mapper.Scrum
{
    public class ScrumChecklistItemMapper : BaseMapper<ScrumChecklistItem, ScrumChecklistItemDto>, IScrumChecklistItemMapper
    {
    }
}