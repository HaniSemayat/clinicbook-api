using Microsoft.AspNetCore.Mvc;

namespace ClinicBook.Api.Controllers;

/// <summary>
/// Provides administrative endpoints for ClinicBook.
/// </summary>
/// <remarks>
/// These endpoints are protected by the Admin API key middleware.
/// A valid X-Admin-Key header is required.
/// </remarks>
[ApiController]
[Route("api/v1/admin")]
[Tags("Administration")]
public class AdminController : ControllerBase
{
    /// <summary>
    /// Checks whether administrative access is authorized.
    /// </summary>
    /// <response code="200">Admin access successfully authorized.</response>
    /// <response code="401">Missing or invalid admin API key.</response>
    /// <response code="500">Admin API key is not configured.</response>
    [HttpGet("status")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult GetStatus()
    {
        return Ok(new
        {
            Status = "Authorized",
            Message = "Admin access granted.",
            Service = "ClinicBook"
        });
    }
}
