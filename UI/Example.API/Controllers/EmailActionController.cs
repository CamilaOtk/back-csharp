using Example.API.Extensions;
using Example.API.Middlewares.Authorization.GrantAccess;
using Example.API.Middlewares.Log;
using Example.API.Models;
using Example.Application.DTOs.EmailAction;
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
    public class EmailActionController : Controller
    {
        private readonly IEmailActionApplication emailActionApplication;
        private readonly ILogger logger;

        public EmailActionController(ILogger logger, IEmailActionApplication emailActionApplication)
        {
            this.emailActionApplication = emailActionApplication;
            this.logger = logger;
            Runtime.Start();
        }

        /// <summary>
        /// List all email actions
        /// </summary>
        /// <param name="model"></param>
        /// <returns>List from doctors</returns>
        /// <response code="200">Returns list of email actions</response>
        /// <response code="400">Error in authentication</response>
        /// <response code="403">Invalid token</response>
        /// <response code="404">Result contains notifications</response>
        [HttpGet]
        [ApiAuthorize]
        [ProducesResponseType(typeof(EmailActionDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Get([FromQuery] QueryFiltros<EmailActionDto> model)
        {
            try
            {
                var entities = await emailActionApplication.Get(model.Index.GetValueOrDefault(), model.PerPage.GetValueOrDefault(), model.Filter, true);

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
        /// Get by email action
        /// </summary>
        /// <param name="id"></param>
        /// <returns>Doctor</returns>
        /// <response code="200">Return email action selected</response>
        /// <response code="400">Error in authentication</response>
        /// <response code="403">Invalid token</response>
        /// <response code="404">Result contains notifications</response>
        [HttpGet("{id}")]
        [ApiAuthorize]
        [ProducesResponseType(typeof(EmailActionDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            try
            {
                var entity = await emailActionApplication.GetById(id);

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
        /// Create email action
        /// </summary>
        /// <param name="model"></param>
        /// <response code="201">Return new email action</response>
        /// <response code="400">Error in authentication</response>
        /// <response code="403">Invalid token</response>
        /// <response code="404">Result contains notifications</response>
        [HttpPost]
        [ApiAuthorize]
        [ProducesResponseType(typeof(EmailActionDto.EmailActionPOST), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Add([FromBody] EmailActionDto.EmailActionPOST model)
        {
            try
            {
                EmailActionDto emailAction = await emailActionApplication.Add(model.Convert<EmailActionDto>());

                if (Runtime.IsValid())
                    return Created("EmailAction", emailAction);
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
        /// Update email action
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <response code="204">Email action updated</response>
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
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] EmailActionDto.EmailActionPUT model)
        {
            try
            {
                var obj = model.Convert<EmailActionDto>();
                obj.Id = id;

                await emailActionApplication.Update(obj);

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
        /// Delete email action
        /// </summary>
        /// <param name="id"></param>
        /// <response code="202">Email action deleted</response>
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
                emailActionApplication.Remove(id);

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