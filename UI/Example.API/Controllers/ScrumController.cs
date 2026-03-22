using Example.API.Middlewares.Log;
using Example.API.Models;
using Example.Application.DTOs.User;
using Example.Application;
using Example.Application.Interfaces;
using Example.Domain.Entities.Interfaces.Entities;
using Example.Infrastruture.Notification;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Text;
using System.Threading.Tasks;
using Example.API.Middlewares.Authorization.GrantAccess;

namespace Example.API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class ScrumController : Controller
    {
        private readonly ILogger logger;
        private readonly IConfiguration Configuration;
        private readonly IScrumApplication scrumApplication;

        public ScrumController(ILogger logger, IScrumApplication scrumApplication, IConfiguration Configuration)
        {
            this.logger = logger;
            this.Configuration = Configuration;
            this.scrumApplication = scrumApplication;
            Runtime.Start();
        }

        /// <summary>
        /// List strings
        /// </summary>
        /// <returns>List from strings</returns>
        /// <response code="200">Returns list of strings</response>
        /// <response code="400">Error in authentication</response>
        /// <response code="403">Invalid token</response>
        /// <response code="404">Result contains notifications</response>
        [HttpGet]
        [ApiAuthorize]
        [ProducesResponseType(typeof(string[]), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Get()
        {
            try
            {
                    return Ok(new string[] {});
            }
            catch (System.Exception e)
            {
                logger.LogError(e.Message, e);
                return BadRequest(new GenericResponse(e));
            }
        }
    }
}