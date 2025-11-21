using CargoManagement.Application.Features.Package.CreatePackage;
using CargoManagement.Application.Features.Package.GetFilteredPaginatedPackages;
using CargoManagement.Application.Features.Package.GetPackageById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoManagement.API.Controllers
{
    //[Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PackageController(ISender sender) : ControllerBase
    {

        private readonly ISender _sender = sender;

        [HttpPost]
        [Route("CreatePackage")]
        public async Task<IActionResult> CreatePackage([FromBody] CreatePackageCommand createPackageCommand, CancellationToken cancellationToken)
        {
            var response = await _sender.Send(createPackageCommand, cancellationToken);
            if (response.IsSuccess)
                return Ok(new { code = "200", message = "OK" });
            return BadRequest(new { message = response.Error.Message, errors = response.Error.Errors });
        }


        [HttpGet]
        [Route("GetPackageById")]
        public async Task<IActionResult> GetPackageById([FromQuery] GetPackageByIdQuery getPackageById, CancellationToken cancellationToken)
        {
            var response = await _sender.Send(getPackageById, cancellationToken);
            if (response.IsSuccess)
                return Ok(new { code = "200", message = "OK", data = response.Value });
            return BadRequest(new { message = response.Error.Message, errors = response.Error.Errors });
        }

        [HttpGet]
        [Route("GetFilteredPaginatedPackages")]
        public async Task<IActionResult> GetFilteredPaginatedPackages([FromQuery] GetFilteredPaginatedPackagesQuery getFilteredPaginatedPackagesQuery, CancellationToken cancellationToken)
        {
            var response = await _sender.Send(getFilteredPaginatedPackagesQuery, cancellationToken);
            if (response.IsSuccess)
                return Ok(new { code = "200", message = "OK", data = response.Value });
            return NotFound(new { message = response.Error.Message, errors = response.Error.Errors });
        }
    }
}
