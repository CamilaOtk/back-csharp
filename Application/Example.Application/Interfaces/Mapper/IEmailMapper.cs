using Example.Application.DTOs.Email;
using Example.Application.Interfaces.Mapper.Base;
using Example.Domain.Entities;

namespace Example.Application.Interfaces.Mapper
{
    public interface IEmailMapper : IBaseMapper<Email, EmailDto>
    {

    }
}
