using Example.Application.DTOs.User;
using Example.Application.Interfaces.Base;
using Example.Domain.Core.Interfaces.Services.Aws;
using Example.Domain.Helper;
using System.IO;
using System.Threading.Tasks;

namespace Example.Application.Interfaces
{
    public interface IUserApplication : IBaseApplication<UserDto>
    {
        Task<UserDto> GetUserByEmailAndPassword(string email, string password);
        Task<UserDto> GetUserByCpf(string cpf);
        Task Remove(int id, IBuckets3AWS buckets3AWS);
        Task<UserDto> InsertImage(Stream file, string contentType, int id, IBuckets3AWS buckets3AWS);
        Task<UserDto> DeleteImage(int id, IBuckets3AWS buckets3AWS);
        Task AlterStatus(int id);
        Task<UserDto> Add(UserDto obj, TermStatus termUserStatus);
    }
}