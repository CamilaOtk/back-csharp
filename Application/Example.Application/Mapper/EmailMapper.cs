using AutoMapper;
using Example.Application.DTOs.ActionEmail;
using Example.Application.DTOs.Email;
using Example.Application.DTOs.EmailAction;
using Example.Application.Interfaces.Mapper;
using Example.Application.Mapper.Base;
using Example.Domain.Entities;
using System.Collections.Generic;

namespace Example.Application.Mapper
{
    public class EmailMapper : BaseMapper<Email, EmailDto>, IEmailMapper
    {
        private readonly IMapper mapper;

        public EmailMapper()
        {
            MapperConfiguration configuration = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Email, EmailDto>();
                cfg.CreateMap<EmailDto, Email>();

                cfg.CreateMap<EmailAction, EmailActionDto>();
                cfg.CreateMap<EmailActionDto, EmailAction>();

                cfg.CreateMap<ActionEmail, ActionEmailDto>();
                cfg.CreateMap<ActionEmailDto, ActionEmail>();
            });

            mapper = configuration.CreateMapper();
            mapper.ConfigurationProvider.CompileMappings();
        }

        public override Email MapperDtoToEntity(EmailDto entity_DTO)
        {
            return mapper.Map<Email>(entity_DTO);
        }

        public override IEnumerable<EmailDto> MapperList(IEnumerable<Email> entities)
        {
            return mapper.Map<IEnumerable<EmailDto>>(entities);
        }

        public override EmailDto MapperEntityToDto(Email entity)
        {
            return mapper.Map<EmailDto>(entity);
        }
    }
}