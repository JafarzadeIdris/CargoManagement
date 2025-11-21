using CargoManagement.Application.Features.Manifest.CreateManifest;
using CargoManagement.Application.Features.Manifest.GetManifestById;
using CargoManagement.Application.Features.Manifest.GetPaginatedManifests;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagement.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ManifestController(ISender sender) : ControllerBase
    {
        private readonly ISender _sender = sender;

        [HttpPost]
        [Route("CreateManifest")]
        public async Task<IActionResult> CreateManifest([FromBody] CreateManifestCommand createManifestCommand, CancellationToken cancellationToken)
        {
            var response = await _sender.Send(createManifestCommand, cancellationToken);
            if (response.IsSuccess)
                return Ok(new { code = "200", message = "OK" });
            return BadRequest(new { message = response.Error.Message, errors = response.Error.Errors });
        }

        [HttpGet]
        [Route("GetManifestById")]
        public async Task<IActionResult> GetManifestById([FromQuery] GetManifestByIdQuery getManifestByIdQuery, CancellationToken cancellationToken)
        {
            var response = await _sender.Send(getManifestByIdQuery, cancellationToken);
            if (response.IsSuccess)
                return Ok(new { code = "200", message = "OK", data = response.Value });
            return BadRequest(new { message = response.Error.Message, errors = response.Error.Errors });
        }

        [HttpGet]
        [Route("GetPaginateManifest")]
        public async Task<IActionResult> GetPaginateManifest([FromQuery] GetPaginatedManifestsQuery getPaginatedManifestsQuery, CancellationToken cancellationToken)
        {
            var response = await _sender.Send(getPaginatedManifestsQuery, cancellationToken);
            if (response.IsSuccess)
                return Ok(new { code = "200", message = "OK", data = response.Value });
            return BadRequest(new { message = response.Error.Message, errors = response.Error.Errors });
        }
    }
}
