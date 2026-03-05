using Microsoft.AspNetCore.Mvc;
using EMAIL.API1.Application.DTOs.Response;

namespace EMAIL.API1.Controllers;

[ApiController]
[Route("api/health")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        var response = new SuccessResponse<object>
        {
            Message = "Email Service Running",
            RequestId = HttpContext.Items["RequestId"]?.ToString() ?? "",
            Data = null
        };

        return Ok(response);
    }
}