using AutoMapper;
using Example.Application.Interfaces.Mapper.Base;
using System.Collections.Generic;

namespace Example.Application.Mapper.Base
{
    public abstract class BaseMapper<TRequest, TResponse> : IBaseMapper<TRequest, TResponse> where TRequest : class
    {
        private readonly IMapper mapper;

        public BaseMapper()
        {
            MapperConfiguration configuration = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<TRequest, TResponse>();
                cfg.CreateMap<TResponse, TRequest>();
            });

            mapper = configuration.CreateMapper();
        }

        public virtual TRequest MapperDtoToEntity(TResponse entity_DTO)
        {
            return mapper.Map<TRequest>(entity_DTO);
        }

        public virtual IEnumerable<TResponse> MapperList(IEnumerable<TRequest> entities)
        {
            return mapper.Map<IEnumerable<TResponse>>(entities);
        }

        public virtual TResponse MapperEntityToDto(TRequest entity)
        {
            return mapper.Map<TResponse>(entity);
        }
    }
}