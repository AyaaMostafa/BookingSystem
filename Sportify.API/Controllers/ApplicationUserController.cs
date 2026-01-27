using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sportify.Application.Bases;
using Sportify.Application.Features.ApplicationUser.Models;

namespace Sportify.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApplicationUserController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ApplicationUserController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterCommand command)
        {
            if (!ModelState.IsValid)
                return BadRequest(Response<object>.BadRequest("Invalid input data"));

            try
            {
                var response = await _mediator.Send(command);
                return StatusCode((int)response.StatusCode, response);
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("DbContext"))
            {
                return StatusCode(500, Response<object>.BadRequest("Database operation failed: " + ex.Message));
            }
        }

        [HttpGet("confirm-email")]
        public async Task<IActionResult> ConfirmEmail([FromQuery] ConfirmEmailCommand command)
        {
            try
            {
                var response = await _mediator.Send(command);
                return StatusCode((int)response.StatusCode, response);
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("DbContext"))
            {
                return StatusCode(500, Response<object>.BadRequest("Database operation failed: " + ex.Message));
            }
        }
    }
}