using Example.Domain.Core.Interfaces.Repositories.Base;
using Example.Domain.Entities;
using Example.Domain.Entities.Scrum;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Example.Domain.Core.Interfaces.Repositories
{
    public interface IUserRepository : IBaseRepository<User>
    {
        Task<User> GetUserByEmailAndPassword(string email, string password);
        Task<User> GetUserByCpf(string cpf);
        Task<User> UploadImageUser(int id, string url);
        Task<bool> PermissionController(string name, bool status, int typeuser);
        Task<bool> PermissionEndPoint(string nameControler, string nameEndPoint, bool status, int typeuser);
        //Task<IEnumerable<PermissionUser.Permission>> Permissions();
        //Task<IEnumerable<PermissionUser.Permission>> Permissions(int userId);
        Task AlterStatus(int id);
        Task<bool> VerifyUserExistByEmailAndCPF(string email, string cpf);

    }
}