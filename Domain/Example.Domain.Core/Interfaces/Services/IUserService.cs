using Example.Domain.Core.Interfaces.Services.Aws;
using Example.Domain.Core.Interfaces.Services.Base;
using Example.Domain.Entities;
using Example.Domain.Entities.Scrum;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Example.Domain.Core.Interfaces.Services
{
    public interface IUserService : IBaseService<User>
    {
        Task<User> GetUserByEmailAndPassword(string email, string password);
        Task<User> GetUserByCpf(string cpf);
        Task<User> InsertImage(Stream file, string contentType, int id, IBuckets3AWS buckets3AWS);
        Task<User> DeleteImage(int id, IBuckets3AWS buckets3AWS, User user);
        Task PermissionController(string name, bool status, int typeuser);
        Task PermissionEndPoint(string nameControler, string nameEndPoint, bool status, int typeuser);
        //Task<IEnumerable<PermissionUser.Permission>> Permissions();
        //Task<IEnumerable<PermissionUser.Permission>> Permissions(int userId);
        Task AlterStatus(int id);
        Task<bool> VerifyUserExistByEmailAndCPF(string email, string cpf);
    }
}