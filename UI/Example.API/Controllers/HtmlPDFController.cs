using Example.API.Middlewares.Authorization.GrantAccess;
using Example.API.Middlewares.Log;
using Example.API.Models;
using Example.Application.DTOs.HtmlPDF;
using Example.Application.Interfaces;
using Example.Domain.Core.Interfaces.Services.Aws;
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
    public class HtmlPDFController : Controller
    {
        private readonly ILogger logger;
        private readonly IHtmlPDFApplication htmlPDFApplication;
        private readonly IBuckets3AWS buckets3AWS;

        public HtmlPDFController(ILogger logger, IHtmlPDFApplication htmlPDFApplication, IBuckets3AWS buckets3AWS)
        {
            this.logger = logger;
            this.htmlPDFApplication = htmlPDFApplication;
            this.buckets3AWS = buckets3AWS;
            Runtime.Start();
        }

        /// <summary>
        /// List all html to pdf
        /// </summary>
        /// <param name="model"></param>
        /// <returns>List from articles</returns>
        /// <response code="200">Returns list of html to pdf</response>
        /// <response code="400">Error in authentication</response>
        /// <response code="403">Invalid token</response>
        /// <response code="404">Result contains notifications</response>
        //[HttpGet]
        //[ApiAuthorize]
        //[ProducesResponseType(typeof(Application.DTOs.Article.Article), StatusCodes.Status200OK)]
        //[ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(typeof(string), StatusCodes.Status401Unauthorized)]
        //[ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        //[ProducesResponseType(typeof(string), StatusCodes.Status403Forbidden)]
        //public async Task<IActionResult> Get([FromQuery] QueryFiltros<HtmlPDFDto> model)
        //{
        //    try
        //    {
        //        QueryFiltros<HtmlPDFDto> entities = await htmlPDFApplication.Get(model.Index.GetValueOrDefault(), model.PerPage.GetValueOrDefault(), model.Filter, true);

        //        if (Runtime.IsValid())
        //            return Ok(new GenericResponse(entities.AsHash()));
        //        else
        //            return NotFound(new GenericResponse(false, Runtime.Notifications, "Result contains notifications"));
        //    }
        //    catch (System.Exception e)
        //    {
        //        logger.LogError(e.Message, e);
        //        return BadRequest(new GenericResponse(e));
        //    }
        //}

        /// <summary>
        /// Create html template
        /// </summary>
        /// <param name="model"></param>
        /// <param name="file"></param>
        /// <response code="201">Return new html to pdf</response>
        /// <response code="400">Error in authentication</response>
        /// <response code="403">Invalid token</response>
        /// <response code="404">Result contains notifications</response>
        [HttpPost]
        [ApiAuthorize]
        [ProducesResponseType(typeof(HtmlPDFDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Create(IFormFile file, [FromForm] PostHtml model)
        {
            try
            {
                HtmlPDFDto htmlPDF = new HtmlPDFDto()
                {
                    Name = model.TypeLayout.ToString(),
                    Description = model.Description
                };

                HtmlPDFDto entities = await htmlPDFApplication.Add(htmlPDF);

                entities = await htmlPDFApplication.InsertHtml(file.OpenReadStream(), file.ContentType, entities.Id, buckets3AWS);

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
        /// Generator pdf
        /// </summary>
        /// <param name="generatorPDF"></param>
        /// <response code="201">Return new html to pdf</response>
        /// <response code="400">Error in authentication</response>
        /// <response code="403">Invalid token</response>
        /// <response code="404">Result contains notifications</response>
        [HttpPost("Generator")]
        [ApiAuthorize]
        [ProducesResponseType(typeof(GeneratorPDF), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Generator([FromBody] GeneratorPDF generatorPDF)
        {
            try
            {
                //Criar um campo para guardar a url gerada pelo BUCKET AWS, para não consumir toda hora o upload.
                var result = await htmlPDFApplication.Generator(generatorPDF, buckets3AWS);

                if (Runtime.IsValid())
                    return Ok(new GenericResponse(true, new { url = result }));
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
        /// Delete html
        /// </summary>
        /// <param name="id"></param>
        /// <response code="202">Note in html deleted</response>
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
                htmlPDFApplication.Remove(id);

                if (Runtime.IsValid())
                    return Accepted(new GenericResponse(true, "Registro excluído com sucesso"));
                else
                    return NotFound(new GenericResponse(false, Runtime.Notifications, "Result contains notifications"));
            }
            catch (System.Exception e)
            {
                return BadRequest(new GenericResponse(e));
            }
        }
    }
}
