using Microsoft.AspNetCore.Mvc;
using EMAIL.API1.Application.Interfaces;
using EMAIL.API1.Application.DTOs.Request;
using EMAIL.API1.Application.DTOs.Response;

namespace EMAIL.API1.Controllers;

[ApiController]
[Route("v1.0.1/otp")]
public class OtpController : ControllerBase
{
    private readonly IEmailService _emailService;

    public OtpController(IEmailService emailService)
    {
        _emailService = emailService;
    }

    [HttpPost("send")]
    public async Task<IActionResult> SendOtp([FromBody] SendOtpRequest request)
    {
        await _emailService.SendOtpAsync(request.Email);

        var response = new SuccessResponse<object>
        {
            Message = "OTP sent successfully",
            RequestId = HttpContext.Items["RequestId"]?.ToString() ?? "",
            Data = null
        };

        return Ok(response);
    }

    [HttpPost("verify")]
    public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpRequest request)
    {
        var verified = await _emailService.VerifyOtpAsync(request.Email, request.Otp);

        if (!verified)
        {
            var error = new ErrorResponse
            {
                ErrorCode = "INVALID_OTP",
                Message = "Invalid or expired OTP",
                RequestId = HttpContext.Items["RequestId"]?.ToString() ?? ""
            };

            return BadRequest(error);
        }

        var response = new SuccessResponse<object>
        {
            Message = "Email verified successfully",
            RequestId = HttpContext.Items["RequestId"]?.ToString() ?? "",
            Data = null
        };

        return Ok(response);
    }
}