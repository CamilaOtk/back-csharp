using Example.Application.DTOs.User;
using Example.Application.Interfaces.Mapper.Base;
using Example.Domain.Entities;
using Example.Domain.Entities.Scrum;

namespace Example.Application.Interfaces.Mapper
{
    public interface IUserMapper : IBaseMapper<User, UserDto>
    {
    }
}