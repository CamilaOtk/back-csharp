using Example.Application.DTOs.User;
using Example.Application.Interfaces;
using Example.Application.Interfaces.Mapper;
using Example.Domain.Core.Interfaces.Services;
using Example.Domain.Core.Interfaces.Services.Aws;
using Example.Domain.Entities.Interfaces.Entities;
using Example.Domain.Helper;
using Example.Infrastruture.Notification;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Example.Application
{
    public class UserApplication : IUserApplication
    {
        private readonly IUserService service;
        // private readonly ITermUserService serviceTU;
        // private readonly IUserArticleService serviceUA
        private readonly IUserMapper mapper;

        public UserApplication(IUserService service, IUserMapper mapper)
        {
            this.mapper = mapper;
            this.service = service;
        }

        public virtual Task<UserDto> Add(UserDto obj)
        {
            throw new NotImplementedException();
        }

        public virtual async Task<UserDto> Add(UserDto obj, TermStatus termUserStatus)
        {
            obj.RegistrationDate = DateTime.UtcNow;
            obj.LastChange = DateTime.UtcNow;

            if (!await service.VerifyUserExistByEmailAndCPF(obj.Email, obj.Cpf))
            {
                Runtime.AddNotification(new Notification(Guid.NewGuid(),
                    "Erro CPF ou Email já utilizado", "400"));
                return null;
            }
            var user = await service.Add(mapper.MapperDtoToEntity(obj));

            return mapper.MapperEntityToDto(user);
        }

        public async Task AddDefaultUser(UserDto obj)
        {
            obj.RegistrationDate = DateTime.UtcNow;
            obj.LastChange = DateTime.UtcNow;

            mapper.MapperEntityToDto(await service.Add(mapper.MapperDtoToEntity(obj)));
        }

        public async Task AlterStatus(int id)
        {
            await service.AlterStatus(id);
        }

        public async Task<UserDto> InsertImage(Stream file, string contentType, int id, IBuckets3AWS buckets3AWS)
        {
            UserDto user = await GetById(id);
            if (user == null || file.Length == 0)
            {
                Runtime.AddNotification(new Notification(Guid.NewGuid(),
                    $"Erro ao processar a requisição;Usuário: {user?.Name};Tamanho arquivo: {file.Length}", "400"));
                return null;
            }

            user = mapper.MapperEntityToDto(await service.InsertImage(file, contentType, id, buckets3AWS));
            return user;
        }

        public async Task<UserDto> DeleteImage(int id, IBuckets3AWS buckets3AWS)
        {
            UserDto user = await GetById(id);
            if (user == null)
            {
                Runtime.AddNotification(new Notification(Guid.NewGuid(), "Registro não encontrado", "400"));
                return null;
            }

            return mapper.MapperEntityToDto(await service.DeleteImage(id, buckets3AWS, mapper.MapperDtoToEntity(user)));
        }

        public async Task<QueryFiltros<UserDto>> Get(int page = 1, int perPage = 10, string filter = null, bool desc = true)
        {
            var count = await service.Count(filter);
            return new QueryFiltros<UserDto>()
            {
                Index = page,
                Total = count,
                Pages = (int)Math.Ceiling((decimal)count / perPage),
                PerPage = perPage,
                Dados = mapper.MapperList(await service.Get(page, perPage, filter, desc))
            };
        }
        public async Task<UserDto> GetById(int id)
        {
            return mapper.MapperEntityToDto(await service.GetById(id));
        }

        /// <summary>
        /// Use Task Remove(int id, IBuckets3AWS buckets3AWS)
        /// </summary>
        /// <param name="Id"></param>
        /// <exception cref="NotImplementedException"></exception>
        public void Remove(int Id)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        ///  Remove Image and User
        /// </summary>
        /// <param name="id"></param>
        /// <param name="buckets3AWS"></param>
        /// <returns></returns>
        public async Task Remove(int id, IBuckets3AWS buckets3AWS)
        {
            var data = await GetById(id);

            if (data == null)
                Runtime.AddNotification(new Notification(Guid.NewGuid(), "Registro não encontrado", "400"));
            else
            {
                if (data.PhotoUser != null && data.PhotoUser != string.Empty)
                    data = mapper.MapperEntityToDto(await service.DeleteImage(id, buckets3AWS, mapper.MapperDtoToEntity(data)));

                if (data.PhotoUser != string.Empty && data.PhotoUser != null)
                    Runtime.AddNotification(new Notification(Guid.NewGuid(), "É necessário excluir a imagem vinculada ao usuário", "400"));
                else
                {
                    service.Remove(id);
                }
            }
        }
        public async Task Update(UserDto obj)
        {
            var data = await GetById(obj.Id);


            if (data == null)
                Runtime.AddNotification(new Notification(Guid.NewGuid(), "Registro não encontrado", "400"));
            else
            {
                if (obj.Password == null || obj.Password == string.Empty)
                    obj.Password = data.Password;
                obj.PhotoUser = data.PhotoUser;


                obj.LastChange = DateTime.UtcNow;
                obj.RegistrationDate = data.RegistrationDate;
                await service.Update(mapper.MapperDtoToEntity(obj));
            }
        }

        public virtual async Task<UserDto> GetUserByEmailAndPassword(string email, string password)
        {
            return mapper.MapperEntityToDto(await service.GetUserByEmailAndPassword(email, password));
        }

        public virtual async Task<UserDto> GetUserByCpf(string cpf)
        {
            return mapper.MapperEntityToDto(await service.GetUserByCpf(cpf));
        }
    }
}
