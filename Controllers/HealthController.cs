using Microsoft.AspNetCore.Mvc;

namespace EMAIL.API1.Controllers;

[ApiController]
[Route("api/health")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok("Email Service Running");
    }
}