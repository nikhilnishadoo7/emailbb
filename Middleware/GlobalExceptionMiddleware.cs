using System.Text.Json;
using EMAIL.API1.Application.DTOs.Response;

namespace EMAIL.API1.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public GlobalExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception)
        {
            var requestId = context.Items["RequestId"]?.ToString();

            var error = new ErrorResponse
            {
                ErrorCode = "INTERNAL_ERROR",
                Message = "Unexpected server error",
                Service = "email-service",
                RequestId = requestId
            };

            context.Response.StatusCode = 500;
            context.Response.ContentType = "application/json";

            await context.Response.WriteAsync(JsonSerializer.Serialize(error));
        }
    }
}