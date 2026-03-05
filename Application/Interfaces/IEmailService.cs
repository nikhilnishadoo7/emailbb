using EMAIL.API1.Application.DTOs.Request;

namespace EMAIL.API1.Application.Interfaces;

public interface IEmailService
{
    Task SendOtpAsync(string email);
    Task<bool> VerifyOtpAsync(string email, string otp);
}