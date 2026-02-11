using Dapper;
using Example.API.Extensions;
using Example.API.Middlewares.Authorization.GrantAccess;
using Example.API.Middlewares.Log;
using Example.API.Models;
using Example.Application.DTOs.User;
using Example.Application.Interfaces;
using Example.Domain.Core.Interfaces.Services.Aws;
using Example.Domain.Entities.Interfaces.Entities;
using Example.Infrastruture.Notification;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Text;
using System.Threading.Tasks;

namespace Example.API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class UserController : Controller
    {
        private readonly IUserApplication userApplication;
        private readonly ILogger logger;
        private readonly IBuckets3AWS buckets3AWS;
        private readonly IConfiguration Configuration;

        public UserController(ILogger logger, IUserApplication userApplication, IBuckets3AWS buckets3AWS, IConfiguration Configuration)
        {
            this.Configuration = Configuration;
            this.userApplication = userApplication;
            this.buckets3AWS = buckets3AWS;
            this.logger = logger;
            Runtime.Start();
        }

        /// <summary>
        /// List all users
        /// </summary>
        /// <param name="model"></param>
        /// <returns>List from users</returns>
        /// <response code="200">Returns list of users</response>
        /// <response code="400">Error in authentication</response>
        /// <response code="403">Invalid token</response>
        /// <response code="404">Result contains notifications</response>
        [HttpGet]
        //[ApiAuthorize]
        [AllowAnonymous]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Get([FromQuery] QueryFiltros<UserDto> model)
        {
            try
            {
                var entities = await userApplication.Get(model.Index.GetValueOrDefault(), model.PerPage.GetValueOrDefault(), model.Filter, true);

                foreach (var entity in entities.Dados.AsList())
                    entity.Password = entity.Password.EncryptString(Encoding.UTF8.GetBytes(Configuration["Secret:EncryptorKey"]), Encoding.UTF8.GetBytes(Configuration["Secret:EncryptorKeyIv"]));

                if (Runtime.IsValid())
                    return Ok(new GenericResponse(entities.AsHash()));
                else
                    return NotFound(new GenericResponse(false, Runtime.Notifications, "Result contains notifications"));
            }
            catch (System.Exception e)
            {
                logger.LogError(e.Message, e);
                return BadRequest(new GenericResponse(e));
            }
        }

        /// <summary>
        /// Get by user
        /// </summary>
        /// <param name="id"></param>
        /// <returns>user</returns>
        /// <response code="200">Return user selected</response>
        /// <response code="400">Error in authentication</response>
        /// <response code="403">Invalid token</response>
        /// <response code="404">Result contains notifications</response>
        [HttpGet("{id}")]
        [ApiAuthorize]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            try
            {
                var entity = await userApplication.GetById(id);

                entity.Password = entity.Password.EncryptString(Encoding.UTF8.GetBytes(Configuration["Secret:EncryptorKey"]), Encoding.UTF8.GetBytes(Configuration["Secret:EncryptorKeyIv"]));

                if (entity == null)
                    return NotFound(new GenericResponse(false, $"Registro não encontrado"));

                if (Runtime.IsValid())
                    return Ok(new GenericResponse(entity.AsHash()));
                else
                    return NotFound(new GenericResponse(false, Runtime.Notifications, "Result contains notifications"));
            }
            catch (System.Exception e)
            {
                logger.LogError(e.Message, e);
                return BadRequest(new GenericResponse(e));
            }
        }

        /// <summary>
        /// Create user
        /// </summary>
        /// <param name="model"></param>
        /// <response code="201">Return new user</response>
        /// <response code="400">Error in authentication</response>
        /// <response code="403">Invalid token</response>
        /// <response code="404">Result contains notifications</response>
        [HttpPost]
        [ApiAuthorize]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Add([FromBody] UserPost model)
        {
            try
            {
                UserDto user =
                await userApplication.Add(model.Convert<UserDto>(), model.TermUserStatus);
                if (Runtime.IsValid())
                {
                    user.Password = user.Password.EncryptString(Encoding.UTF8.GetBytes(Configuration["Secret:EncryptorKey"]), Encoding.UTF8.GetBytes(Configuration["Secret:EncryptorKeyIv"]));
                    return Created("User", user);
                }
                else
                    return BadRequest(new GenericResponse(false, Runtime.Notifications, "Error in authentication"));

            }
            catch (System.Exception e)
            {
                logger.LogError(e.Message, e);
                return BadRequest(new GenericResponse(e));
            }
        }

        /// <summary>
        /// Create Default user
        /// </summary>
        /// <param name="model"></param>
        /// <response code="201">Return new user</response>
        /// <response code="400">Error in authentication</response>
        /// <response code="403">Invalid token</response>
        /// <response code="404">Result contains notifications</response>
        [HttpPost]
        [AllowAnonymous]
        [Route("AddDefaultUser")]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> AddDefaultUser([FromBody] UserPostDefault model)
        {
            try
            {
                var user = model.Convert<UserDto>();
                user.CodeTypeUser = 4;
                user.Status = false;
                user = await userApplication.Add(user, model.TermUserStatus);
                user.Password = user.Password.EncryptString(Encoding.UTF8.GetBytes(Configuration["Secret:EncryptorKey"]), Encoding.ASCII.GetBytes(Configuration["Secret:EncryptorKeyIv"]));

                if (Runtime.IsValid())
                    return Created("User", user);
                else
                    return NotFound(new GenericResponse(false, Runtime.Notifications, "Result contains notifications"));
            }
            catch (System.Exception e)
            {
                logger.LogError(e.Message, e);
                return BadRequest(new GenericResponse(e));
            }
        }

        /// <summary>
        /// Insert image user
        /// </summary>
        /// <param name="id">Id User</param>
        /// <param name="file">IFormFile (file)</param>
        /// <response code="200">Return user</response>
        /// <response code="400">Error in authentication</response>
        /// <response code="403">Invalid token</response>
        /// <response code="404">Result contains notifications</response>
        [HttpPatch]
        [ApiAuthorize]
        [Route("Image/Add/{id}")]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> AddImage([FromRoute] int id, IFormFile file)
        {
            try
            {
                UserDto user = await userApplication.InsertImage(file.OpenReadStream(), file.ContentType, id, buckets3AWS);

                user.Password = user.Password.EncryptString(Encoding.UTF8.GetBytes(Configuration["Secret:EncryptorKey"]), Encoding.ASCII.GetBytes(Configuration["Secret:EncryptorKeyIv"]));

                if (Runtime.IsValid())
                    return Ok(new GenericResponse(true, user, "Sucesso ao subir a imagem"));
                else
                    return NotFound(new GenericResponse(false, Runtime.Notifications, "Result contains notifications"));
            }
            catch (System.Exception e)
            {
                return BadRequest(new GenericResponse(e));
            }
        }

        /// <summary>
        /// Delete image user
        /// </summary>
        /// <param name="id">Id User</param>
        /// <response code="200">Return user</response>
        /// <response code="400">Error in authentication</response>
        /// <response code="403">Invalid token</response>
        /// <response code="404">Result contains notifications</response>
        [HttpPatch]
        [ApiAuthorize]
        [Route("Image/Remove/{id}")]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status202Accepted)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> DeleteImage([FromRoute] int id)
        {
            try
            {
                UserDto user = await userApplication.DeleteImage(id, buckets3AWS);

                user.Password = user.Password.EncryptString(Encoding.UTF8.GetBytes(Configuration["Secret:EncryptorKey"]), Encoding.ASCII.GetBytes(Configuration["Secret:EncryptorKeyIv"]));

                if (Runtime.IsValid())
                    return Ok(new GenericResponse(true, user, "Sucesso ao deletar a imagem"));
                else
                    return NotFound(new GenericResponse(false, Runtime.Notifications, "Result contains notifications"));
            }
            catch (System.Exception e)
            {
                return BadRequest(new GenericResponse(e));
            }
        }

        /// <summary>
        /// Update user
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <response code="204">User updated</response>
        /// <response code="400">Error in authentication</response>
        /// <response code="403">Invalid token</response>
        /// <response code="404">Result contains notifications</response>
        [HttpPut("{id}")]
        [ApiAuthorize]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UserPUT model)
        {
            try
            {
                UserDto user = await userApplication.GetById(id);

                try
                {
                    UserDto convertUser =
                    await userApplication.Add(model.Convert<UserDto>());

                    string resultDecrypt = convertUser.Password.DecryptString(Encoding.UTF8.GetBytes(Configuration["Secret:EncryptorKey"]), Encoding.ASCII.GetBytes(Configuration["Secret:EncryptorKeyIv"]));

                    if (resultDecrypt == user.Password)
                        convertUser.Password = resultDecrypt;
                }
                catch
                {
                    logger.LogInformation("Alterando a senha do usuário " + user.Name);
                }

                UserDto main = model.Convert<UserDto>();

                main.Id = id;

                await userApplication.Update(main);

                if (Runtime.IsValid())
                    return NoContent();
                else
                    return NotFound(new GenericResponse(false, Runtime.Notifications, "Result contains notifications"));
            }
            catch (System.Exception e)
            {
                logger.LogError(e.Message, e);
                return BadRequest(new GenericResponse(e));
            }
        }

        /// <summary>
        /// Delete user
        /// </summary>
        /// <param name="id"></param>
        /// <response code="202">user deleted</response>
        /// <response code="400">Error in authentication</response>
        /// <response code="403">Invalid token</response>
        /// <response code="404">Result contains notifications</response>
        [HttpDelete("{id}")]
        [ApiAuthorize]
        [ProducesResponseType(StatusCodes.Status202Accepted)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Remove([FromRoute] int id)
        {
            try
            {
                await userApplication.Remove(id, buckets3AWS);

                if (Runtime.IsValid())
                    return Accepted(new GenericResponse(true, "Registro excluído com sucesso"));
                else
                    return NotFound(new GenericResponse(false, Runtime.Notifications, "Result contains notifications"));
            }
            catch (System.Exception e)
            {
                logger.LogError(e.Message, e);
                return BadRequest(new GenericResponse(e));
            }
        }


        [HttpPatch("Permission/Controller")]
        [ApiAuthorize]
        [ProducesResponseType(typeof(Application.DTOs.User.Auth.PermissionUser.Controller), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> PermissionController(Application.DTOs.User.Auth.PermissionUser.Controller controller)
        {
            try
            {
                //await userApplication.PermissionController(controller.NameController, controller.Status, controller.TypeUser);

                if (Runtime.IsValid())
                    return Ok(new GenericResponse(true, "Sucesso ao atualizar permissão"));
                else
                    return NotFound(new GenericResponse(false, Runtime.Notifications, "Result contains notifications"));
            }
            catch (System.Exception e)
            {
                logger.LogError(e.Message, e);
                return BadRequest(new GenericResponse(e));
            }
        }

        [HttpPatch("Permission/EndPoint")]
        [ApiAuthorize]
        [ProducesResponseType(typeof(Application.DTOs.User.Auth.PermissionUser.Controller), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> PermissionEndPoint(Application.DTOs.User.Auth.PermissionUser.EndPoint endPoint)
        {
            try
            {
                //await userApplication.PermissionEndPoint(endPoint.NameController, endPoint.NameEndPoint, endPoint.Status, endPoint.TypeUser);

                if (Runtime.IsValid())
                    return Ok(new GenericResponse(true, "Sucesso ao atualizar permissão"));
                else
                    return NotFound(new GenericResponse(false, Runtime.Notifications, "Result contains notifications"));
            }
            catch (System.Exception e)
            {
                logger.LogError(e.Message, e);
                return BadRequest(new GenericResponse(e));
            }
        }

        [HttpPatch("Status/{id}")]
        [ApiAuthorize]
        [ProducesResponseType(typeof(Application.DTOs.User.Auth.PermissionUser.Controller), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> AlterStatus([FromRoute] int id)
        {
            try
            {
                await userApplication.AlterStatus(id);

                if (Runtime.IsValid())
                    return Ok(new GenericResponse(true, "Status alterado com sucesso!!!"));
                else
                    return NotFound(new GenericResponse(false, Runtime.Notifications, "Result contains notifications"));
            }
            catch (System.Exception e)
            {
                logger.LogError(e.Message, e);
                return BadRequest(new GenericResponse(e));
            }
        }
    }
}