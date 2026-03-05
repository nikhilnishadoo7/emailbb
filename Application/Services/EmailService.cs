using Dapper;
using Microsoft.Data.SqlClient;
using MimeKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using EMAIL.API1.Application.Interfaces;

namespace EMAIL.API1.Application.Services;

public class EmailService : IEmailService
{
    private readonly IConfiguration _config;

    public EmailService(IConfiguration config)
    {
        _config = config;
    }

    private SqlConnection CreateConnection()
    {
        return new SqlConnection(_config.GetConnectionString("Default"));
    }

    public async Task SendOtpAsync(string email)
    {
        var otp = new Random().Next(100000, 999999).ToString();

        using var connection = CreateConnection();

        var sql = @"INSERT INTO EmailOtps (Email,Otp,ExpiryTime)
                    VALUES (@Email,@Otp,DATEADD(MINUTE,5,GETDATE()))";

        await connection.ExecuteAsync(sql, new
        {
            Email = email,
            Otp = otp
        });

        var message = new MimeMessage();

        message.From.Add(
            new MailboxAddress(
                "Email Service",
                _config["EmailSettings:Username"]
            ));

        message.To.Add(MailboxAddress.Parse(email));

        message.Subject = "Email Verification OTP";

        message.Body = new TextPart("plain")
        {
            Text = $"Your OTP is {otp}"
        };

        using var smtp = new SmtpClient();

        await smtp.ConnectAsync(
            _config["EmailSettings:SmtpServer"],
            int.Parse(_config["EmailSettings:Port"]!),
            SecureSocketOptions.StartTls);

        await smtp.AuthenticateAsync(
            _config["EmailSettings:Username"],
            _config["EmailSettings:Password"]);

        await smtp.SendAsync(message);

        await smtp.DisconnectAsync(true);
    }

    public async Task<bool> VerifyOtpAsync(string email, string otp)
    {
        using var connection = CreateConnection();

        var sql = @"SELECT TOP 1 *
                    FROM EmailOtps
                    WHERE Email=@Email
                    AND Otp=@Otp
                    AND ExpiryTime > GETDATE()
                    AND IsVerified = 0";

        var result = await connection.QueryFirstOrDefaultAsync(sql, new
        {
            Email = email,
            Otp = otp
        });

        if (result == null)
            return false;

        var update = @"UPDATE EmailOtps
                       SET IsVerified = 1
                       WHERE Email=@Email AND Otp=@Otp";

        await connection.ExecuteAsync(update, new
        {
            Email = email,
            Otp = otp
        });

        return true;
    }
}