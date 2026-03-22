using Example.Application.DTOs.Scrum;
using Example.Application.Interfaces.Mapper.Base;
using Example.Domain.Entities.Scrum;

namespace Example.Application.Interfaces.Mapper.Scrum
{
    public interface IScrumChecklistItemMapper : IBaseMapper<ScrumChecklistItem, ScrumChecklistItemDto>
    {
    }
}