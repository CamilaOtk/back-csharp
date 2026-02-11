using Example.Domain.Core.Interfaces.Repositories;
using Example.Domain.Core.Interfaces.Services;
using Example.Domain.Core.Interfaces.Services.Aws;
using Example.Domain.Entities;
using Example.Domain.Entities.Scrum;
using Example.Domain.Services.Base;
using Example.Infrastruture.Notification;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Example.Domain.Services
{
    public class UserService : BaseService<User>, IUserService
    {
        private readonly IUserRepository userRepository;
        //private readonly IBuckets3AWS Buckets3AWS;

        public UserService(IUserRepository userRepository) : base(userRepository)
        {
            this.userRepository = userRepository;
        }

        public virtual async Task<User> GetUserByEmailAndPassword(string email, string password)
        {
            return await userRepository.GetUserByEmailAndPassword(email, password);
        }

        public async Task<User> GetUserByCpf(string cpf)
        {
            return await userRepository.GetUserByCpf(cpf);
        }

        public virtual async Task<User> InsertImage(Stream file, string contentType, int id, IBuckets3AWS buckets3AWS)
        {
            var response = await buckets3AWS.uploadStreamToS3Async(file, contentType, "users", $"{id}.png");
            if (response == string.Empty)
            {
                Runtime.AddNotification(new Notification(Guid.NewGuid(), "URL do arquivo não recuperada! (AWS S3 BUCKET)", "500"));
                return null;
            }
            else
                return await userRepository.UploadImageUser(id, response);
        }

        public virtual async Task<User> DeleteImage(int id, IBuckets3AWS buckets3AWS, User user)
        {
            await buckets3AWS.Delete(buckets3AWS.GetKeyFile(user.PhotoUser));
            return await userRepository.UploadImageUser(id, string.Empty);
        }

        public virtual async Task PermissionController(string name, bool status, int typeuser)
        {
            var result = await userRepository.PermissionController(name, status, typeuser);

            if (result == false)
                Runtime.AddNotification(new Notification(Guid.NewGuid(), "Permissão não encontrada", "400"));
        }

        public virtual async Task PermissionEndPoint(string nameControler, string nameEndPoint, bool status, int typeuser)
        {
            var result = await userRepository.PermissionEndPoint(nameControler, nameEndPoint, status, typeuser);

            if (result == false)
                Runtime.AddNotification(new Notification(Guid.NewGuid(), "Permissão não encontrada", "400"));
        }
        public virtual async Task AlterStatus(int id)
        {
            await userRepository.AlterStatus(id);
        }

        public async Task<bool> VerifyUserExistByEmailAndCPF(string email, string cpf)
        {
            return await userRepository.VerifyUserExistByEmailAndCPF(email, cpf);
        }



    }
}