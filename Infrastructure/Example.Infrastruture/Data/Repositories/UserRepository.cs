using Dapper;
using Example.Domain.Core.Interfaces.Repositories;
using Example.Domain.Entities;
using Example.Domain.Entities.Scrum;
using Example.Infrastructure.Helper.Interfaces.Helper;
using Example.Infrastruture.Data.Repositories.Base;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Example.Infrastruture.Data.Repositories
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        public UserRepository(IConnectionFactory connectionFactory) : base("tb_Usuarios", connectionFactory)
        {
        }

        public async Task<User> GetUserByEmailAndPassword(string email, string password)
        {
            using (var cn = await connectionFactory.OpenConnectionAsync())
            {
                var query = "SELECT * FROM " + tableName + " WHERE email = @email AND senha = @password AND Excluido = 0";
                
                var retorno = await cn.QueryAsync(query, new { email, password });

                return retorno.Select(MappingToObject).SingleOrDefault();
            }
        }

        public async Task<User> GetUserByCpf(string cpf)
        {
            using (var cn = await connectionFactory.OpenConnectionAsync())
            {
                var retorno = await cn.QueryAsync("SELECT * FROM " + tableName + " WHERE Cpf = @cpf AND [Status] = 1 AND Excluido = 0",
                    new { cpf });

                return retorno.Select(MappingToObject).SingleOrDefault();
            }
        }

        public async Task<User> UploadImageUser(int id, string url)
        {
            using (var cn = await connectionFactory.OpenConnectionAsync())
            {
                await cn.QueryAsync("UPDATE " + tableName + " SET Foto = @url WHERE Id = @id", new { url, id });
                return await GetById(id);
            }
        }

        public async Task<bool> PermissionController(string name, bool status, int typeuser)
        {
            using (var cn = await connectionFactory.OpenConnectionAsync())
            {
                var result = await cn.QueryFirstOrDefaultAsync<int>($@"SELECT Id FROM tb_Controladores WHERE Nome = @name", new { name });
                if (result == 0)
                    return false;
                else
                {
                    await cn.ExecuteAsync($@"UPDATE tb_PermissaoControladores SET Status = @status WHERE ControladorId = @ControllerId AND TipoUsuarioId = @typeuser", new { status, ControllerId = result, typeuser });
                    return true;
                }
            }
        }

        public async Task<bool> PermissionEndPoint(string nameControler, string nameEndPoint, bool status, int typeuser)
        {
            using (var cn = await connectionFactory.OpenConnectionAsync())
            {
                var result = await cn.QueryFirstOrDefaultAsync<int>($@"SELECT Id FROM tb_Controladores WHERE Nome = @nameControler", new { nameControler });
                if (result == 0)
                    return false;

                result = await cn.QueryFirstOrDefaultAsync<int>($@"SELECT Id FROM tb_EndPoints WHERE Nome = @nameEndPoint AND ControladorId = @ControllerId", new { nameEndPoint, ControllerId = result });

                if (result == 0)
                    return false;

                await cn.ExecuteAsync($@"UPDATE tb_PermissaoEndPoints SET Status = @status WHERE EndPointId = @EndPointId AND TipoUsuarioId = @typeuser", new { status, EndPointId = result, typeuser });
                return true;
            }
        }

        public async Task AlterStatus(int id)
        {
            using (var cn = await connectionFactory.OpenConnectionAsync())
            {
                await cn.QueryAsync($@"IF (SELECT [Status] FROM tb_Usuarios WHERE Id = @id) = 1
                        BEGIN 
	                        UPDATE tb_Usuarios SET [Status] = 0 WHERE Id = @id
                        END
                        ELSE 
                        BEGIN 
	                        UPDATE tb_Usuarios SET [Status] = 1 WHERE Id = @id
                        END", new { id });
            }
        }

        public async Task<bool> VerifyUserExistByEmailAndCPF(string email, string cpf)
        {
            using (var cn = await connectionFactory.OpenConnectionAsync())
            {
                var retorno = await cn.QueryAsync("SELECT cpf FROM " + tableName + " WHERE email = @email OR cpf = @cpf AND Excluido = 0",
                    new { email, cpf });
                if (retorno.Count() == 0)
                    return true;
                return false;
            }
        }

    }
}