using Dapper;
using Example.Application.DTOs.User;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Example.API.Middlewares.Authorization.GrantAccess
{
    public class ApiAuthorizeAttribute : Attribute, IAsyncAuthorizationFilter
    {
        private SqlConnection connection;

        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            try
            {
                connection = new SqlConnection("Server=127.0.0.1;Database=3306;User Id=root;Password=TLS_AES_128_GCM_SHA256");
                if (connection == null) throw new InvalidOperationException();

                await connection.OpenAsync();

                UserDto user = JsonConvert.DeserializeObject<UserDto>(context.HttpContext.User.FindFirstValue(ClaimTypes.Name));

                string Controller = string.Empty, EndPoint = string.Empty;
                int UserId = user.Id;

                context.RouteData.Values.AsList().ForEach(x =>
                {
                    if (x.Key == "controller")
                        Controller = x.Value.ToString();
                    else if (x.Key == "action")
                        EndPoint = x.Value.ToString();
                });

                await Verify(Controller, EndPoint);

                var sql = $@"
                        SELECT
                        PC.Status AS {nameof(Permission.ControllerStatus)},
                        PE.Status AS {nameof(Permission.EndPointStatus)}
                        FROM tb_Usuarios U
                        INNER JOIN tb_TipoUsuario TU ON TU.Tipo = U.TipoId
                        INNER JOIN tb_PermissaoControladores PC ON PC.TipoUsuarioId = U.TipoId
                        INNER JOIN tb_PermissaoEndPoints PE ON PE.TipoUsuarioId = U.TipoId
                        INNER JOIN tb_Controladores CO ON CO.Id = PC.ControladorId
                        INNER JOIN tb_EndPoints EP ON EP.Id = PE.EndPointId AND EP.ControladorId = CO.Id
                        WHERE U.Id = @UserId AND EP.Nome = @EndPoint AND CO.Nome = @Controller
                        ORDER BY CO.Id ASC";

                var response = connection.QueryFirstOrDefault<Permission>(sql, new { UserId, Controller, EndPoint });

                if (response == null || response.ControllerStatus == false || response.EndPointStatus == false)
                    context.Result = new ForbidResult();
            }
            catch (Exception e)
            {
                //Ignore
            }
            finally
            {
                await connection.CloseAsync();
            }
        }

        public async Task Verify(string controller, string endpoint)
        {
            var results = await connection.QueryMultipleAsync
                ($@"
                    DECLARE @Controladora int;
                    SET @Controladora = (SELECT Id FROM tb_Controladores WHERE Nome = @controller);

                    SELECT @Controladora;
                    SELECT Id FROM tb_EndPoints WHERE Nome = @endpoint AND ControladorId = @Controladora;",
                    new { controller, endpoint });

            int ControllerId = await results.ReadFirstOrDefaultAsync<int>();
            int EndPointId = await results.ReadFirstOrDefaultAsync<int>();

            if (ControllerId == 0)
            {
                ControllerId = await connection.QueryFirstAsync<int>(@"
                    INSERT INTO tb_Controladores 
                    (Nome, DataCriacao,UltimaAtualizacao)
                    VALUES 
                    (@name, @RegistrationDate, @LastChange);

                    DECLARE @ControladorId int;

                    SET @ControladorId  = (SELECT SCOPE_IDENTITY());

                    INSERT tb_PermissaoControladores (TipoUsuarioId, ControladorId, Status, DataCriacao, UltimaAtualizacao)
                    SELECT Tipo, @ControladorId, 0, GETDATE(), GETDATE()
                    FROM tb_TipoUsuario;

                    SELECT @ControladorId",
                new { Name = controller, RegistrationDate = DateTime.UtcNow, LastChange = DateTime.UtcNow });
            }

            if (EndPointId == 0)
            {
                await connection.ExecuteAsync(@"
                INSERT INTO tb_EndPoints
                (Nome, Descricao, ControladorId, DataCriacao, UltimaAtualizacao)
                VALUES
                (@Name, @Description, @ControllerId, @RegistrationDate, @LastChange);

                INSERT tb_PermissaoEndPoints (TipoUsuarioId, EndPointId, Status, DataCriacao, UltimaAtualizacao)
                SELECT Tipo, (SELECT SCOPE_IDENTITY()), 0, GETDATE(), GETDATE()
                FROM tb_TipoUsuario;",
                new { Name = endpoint, Description = string.Empty, ControllerId, RegistrationDate = DateTime.UtcNow, LastChange = DateTime.UtcNow });
            }
        }

        public class Permission
        {
            public bool ControllerStatus { get; set; }
            public bool EndPointStatus { get; set; }
        }
    }
}
