using Microsoft.AspNetCore.Mvc;
using EMAIL.API1.Application.Interfaces;
using EMAIL.API1.Application.DTOs.Request;

namespace EMAIL.API1.Controllers;

[ApiController]
[Route("v1/otp")]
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

        return Ok(new
        {
            message = "OTP sent successfully"
        });
    }

    [HttpPost("verify")]
    public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpRequest request)
    {
        var verified = await _emailService.VerifyOtpAsync(request.Email, request.Otp);

        if (!verified)
        {
            return BadRequest(new
            {
                message = "Invalid or expired OTP"
            });
        }

        return Ok(new
        {
            message = "Email verified successfully"
        });
    }
}