using Example.API.Middlewares.Log;
using Example.API.Models;
using Example.API.Models.Auth;
using Example.API.Services.Auth;
using Example.Application.DTOs.User;
using Example.Application.DTOs.User.Auth;
using Example.Application.Interfaces;
using Example.Infrastructure.Helper.Interfaces.Helper;
using Example.Infrastruture.Notification;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Example.API.Controllers.Auth
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class AuthController : ControllerBase
    {
        private readonly IEmailHelper emailHelper;
        private readonly IUserApplication userApplication;
        private readonly IConfiguration configuration;
        private readonly ILogger logger;

        public AuthController(ILogger logger, IUserApplication userApplication, IConfiguration configuration, IEmailHelper emailHelper)
        {
            this.emailHelper = emailHelper;
            this.userApplication = userApplication;
            this.configuration = configuration;
            this.logger = logger;
            Runtime.Start();
        }

        /// <summary>
        /// Authenticate JWT TOKEN.
        /// </summary>
        /// <param name="model"></param>
        /// <returns>Authenticating a User and Generating a Token</returns>
        /// <remarks>
        /// Sample example request:
        ///
        ///     POST Auth/Login
        ///     {
        ///        "Email": "example@example.com",
        ///        "Password": "123"
        ///     }
        /// </remarks>
        /// <response code="200">Returns the newly generate token</response>
        /// <response code="400">Error in authentication</response>
        /// <response code="404">register not found</response>
        [HttpPost]
        [Route("Login")]
        [ProducesResponseType(typeof(ResponseAuth), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [AllowAnonymous]
        public async Task<IActionResult> Authenticate([FromBody] Models.Auth.Auth model)
        {
            try
            {
                UserDto user = await userApplication.GetUserByEmailAndPassword(model.Email, model.Password);

                if (user == null)
                    return NotFound(new GenericResponse(false, $"Registro não encontrado"));

                else if (!user.Status)
                    return Forbid();

                TokenService.Generated generated = TokenService.GenerateToken(user, configuration["Secret:Key"]);

                return Ok(new GenericResponse(true, new ResponseAuth()
                {
                    User = user,
                    Auth = generated
                }));
            }
            catch (Exception ex)
            {
                logger.LogError(ex.Message, ex);
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("RetrieveAccount/NewPassword")]
        [ProducesResponseType(typeof(ResponseAuth), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [AllowAnonymous]
        public async Task<IActionResult> GetRetrieveAccountNewPassword(RetrieveAccountNewPassword retrieveAccountNewPassword)
        {
            try
            {
                var result = emailHelper.GetKeyRetrieveAccount(retrieveAccountNewPassword.Key);

                if (result == null)
                    return NotFound(new GenericResponse(false, "Código inválido!"));

                var user = await userApplication.GetById(result.OriginId);

                if (user == null)
                    return NotFound(new GenericResponse(false, $"Usuário não encontrado"));

                if (user.Password == retrieveAccountNewPassword.NewPassword)
                    return NotFound(new GenericResponse(false, $"A nova senha informada é identica a que está cadastrada, informe uma nova senha!"));

                user.Password = retrieveAccountNewPassword.NewPassword;

                await userApplication.Update(user);

                await emailHelper.DeleteKeyRetrieveAccount(retrieveAccountNewPassword.Key);

                return Ok(new GenericResponse(true, "Senha alterada com sucesso"));
            }
            catch (Exception ex)
            {
                logger.LogError(ex.Message, ex);
                return BadRequest(ex.Message);
            }
        }


        [HttpPost]
        [Route("RetrieveAccount")]
        [ProducesResponseType(typeof(ResponseAuth), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [AllowAnonymous]
        public async Task<IActionResult> RetrieveAccount(RetrieveAccount retrieveAccount)
        {
            try
            {
                UserDto user = await userApplication.GetUserByCpf(retrieveAccount.Cpf);

                if (user == null)
                    return NotFound(new GenericResponse(false, $"Registro não encontrado"));

                emailHelper.RetrieveAccount(new Infrastructure.Helper.Email.Models.RetrieveAccount()
                {
                    EmailTo = user.Email,
                    OriginId = user.Id,
                    OriginName = user.Name + " " + user.LastName
                });

                return Ok(new GenericResponse(true, "Verifique seu email!"));
            }
            catch (Exception ex)
            {
                logger.LogError(ex.Message, ex);
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Get all Permissions API
        /// </summary>
        /// <returns></returns>
        //[Authorize]
        //[ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        //[ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(typeof(string), StatusCodes.Status401Unauthorized)]
        //[ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        //[ProducesResponseType(typeof(string), StatusCodes.Status403Forbidden)]
        //[HttpGet("Permissions")]
        //public async Task<IActionResult> Permissions()
        //{
        //    try
        //    {
        //        return Ok(new GenericResponse(true, (await userApplication.Permissions()).Select(x => new
        //        {
        //            Controller = x.Key,
        //            EndPoints = x.AsEnumerable().Select(c => c.EndPointName)
        //        }).ToList()));
        //    }
        //    catch (Exception ex)
        //    {
        //        logger.LogError(ex.Message, ex);
        //        return BadRequest(ex.Message);
        //    }
        //}


        /// <summary>
        /// Check validity token
        /// </summary>
        /// <returns></returns>
        [Authorize]
        [HttpPost("CheckValidityToken")]
        public async Task<IActionResult> ValidvalidatTokenarUsuario()
        {
            try
            {
                UserDto resultado = null;
                if (User.Claims.FirstOrDefault(c => c.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name") != null)
                    resultado = JsonConvert.DeserializeObject<UserDto>(User.Claims.FirstOrDefault(c => c.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").Value);

                if (resultado != null)
                    return Ok(new GenericResponse(true, new
                    {
                        resultado
                    }, "Token validado com sucesso"));
                else
                    return NotFound(new GenericResponse(false, "Não foi possível validar o Token"));
            }
            catch (Exception ex)
            {
                logger.LogError(ex.Message, ex);
                return BadRequest(ex.Message);
            }
        }
    }
}