using Example.API.Extensions;
using Example.API.Middlewares.Authorization.GrantAccess;
using Example.API.Middlewares.Log;
using Example.API.Models;
using Example.Application.DTOs.Email;
using Example.Application.Interfaces;
using Example.Domain.Entities.Interfaces.Entities;
using Example.Infrastruture.Notification;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Example.API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class EmailController : Controller
    {
        private readonly IEmailApplication emailApplication;
        private readonly ILogger logger;

        public EmailController(ILogger logger, IEmailApplication emailApplication)
        {
            this.emailApplication = emailApplication;
            this.logger = logger;
            Runtime.Start();
        }

        /// <summary>
        /// List all emails
        /// </summary>
        /// <param name="model"></param>
        /// <returns>List from doctors</returns>
        /// <response code="200">Returns list of emails</response>
        /// <response code="400">Error in authentication</response>
        /// <response code="403">Invalid token</response>
        /// <response code="404">Result contains notifications</response>
        [HttpGet]
        [ApiAuthorize]
        [ProducesResponseType(typeof(EmailDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Get([FromQuery] QueryFiltros<EmailDto> model)
        {
            try
            {
                var entities = await emailApplication.Get(model.Index.GetValueOrDefault(), model.PerPage.GetValueOrDefault(), model.Filter, true);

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
        /// Get by email
        /// </summary>
        /// <param name="id"></param>
        /// <returns>Doctor</returns>
        /// <response code="200">Return email selected</response>
        /// <response code="400">Error in authentication</response>
        /// <response code="403">Invalid token</response>
        /// <response code="404">Result contains notifications</response>
        [HttpGet("{id}")]
        [ApiAuthorize]
        [ProducesResponseType(typeof(EmailDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            try
            {
                var entity = await emailApplication.GetById(id);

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
        /// Create email
        /// </summary>
        /// <param name="model"></param>
        /// <response code="201">Return new email</response>
        /// <response code="400">Error in authentication</response>
        /// <response code="403">Invalid token</response>
        /// <response code="404">Result contains notifications</response>
        [HttpPost]
        [ApiAuthorize]
        [ProducesResponseType(typeof(EmailDto.EmailPOST), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Add([FromBody] EmailDto.EmailPOST model)
        {
            try
            {
                EmailDto email = await emailApplication.Add(model.Convert<EmailDto>());

                if (Runtime.IsValid())
                    return Created("Email", email);
                else
                {
                    return BadRequest(new GenericResponse(false, Runtime.Notifications, "Error in authentication"));
                }


            }
            catch (System.Exception e)
            {
                logger.LogError(e.Message, e);
                return BadRequest(new GenericResponse(e));
            }
        }



        /// <summary>
        /// Update email
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <response code="204">Email updated</response>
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
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] EmailDto.EmailPUT model)
        {
            try
            {
                var obj = model.Convert<EmailDto>();
                obj.Id = id;

                await emailApplication.Update(obj);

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
        /// Delete email
        /// </summary>
        /// <param name="id"></param>
        /// <response code="202">Email deleted</response>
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
        public IActionResult Remove([FromRoute] int id)
        {
            try
            {
                emailApplication.Remove(id);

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



    }
}