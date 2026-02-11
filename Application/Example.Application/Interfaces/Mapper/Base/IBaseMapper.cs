using System.Collections.Generic;

namespace Example.Application.Interfaces.Mapper.Base
{
    public interface IBaseMapper<TRequest, TResponse> where TRequest : class
    {
        public TRequest MapperDtoToEntity(TResponse entity_DTO);

        public IEnumerable<TResponse> MapperList(IEnumerable<TRequest> entities);

        public TResponse MapperEntityToDto(TRequest entity);
    }
}