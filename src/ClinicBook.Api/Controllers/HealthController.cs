using Microsoft.AspNetCore.Mvc;

namespace ClinicBook.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        var response = new
        {
            Status = "Healthy",
            Service = "ClinicBook.Api",
            Timestamp = DateTimeOffset.UtcNow
        };

        return Ok(response);
    }
}
