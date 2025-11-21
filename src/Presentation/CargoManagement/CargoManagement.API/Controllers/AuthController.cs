using CargoManagement.Application.Features.Auth.GenerateToken;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(ISender sender) : ControllerBase
    {
        private readonly ISender _sender = sender;

        [HttpPost]
        [Route("GenerateToken")]
        public async Task<IActionResult> GenerateToken([FromBody] GenerateTokenCommand command, CancellationToken cancellationToken)
        {
            var response = await _sender.Send(command, cancellationToken);
            if (response.IsSuccess)
                return Ok(new { code = "200", message = "OK", data = response.Value });
            return BadRequest(new { message = response.Error.Message, errors = response.Error.Errors });
        }
    }
}
