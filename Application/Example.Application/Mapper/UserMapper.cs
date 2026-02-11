using Example.Application.DTOs.User;
using Example.Application.Interfaces.Mapper;
using Example.Application.Mapper.Base;
using Example.Domain.Entities;
using Example.Domain.Entities.Scrum;

namespace Example.Application.Mapper
{
    public class UserMapper : BaseMapper<User, UserDto>, IUserMapper
    {
    }
}