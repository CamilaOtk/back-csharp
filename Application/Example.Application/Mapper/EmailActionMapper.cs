using Example.Application.DTOs.EmailAction;
using Example.Application.Interfaces.Mapper;
using Example.Application.Mapper.Base;
using Example.Domain.Entities;

namespace Example.Application.Mapper
{
    public class EmailActionMapper : BaseMapper<EmailAction, EmailActionDto>, IEmailActionMapper
    {

    }
}