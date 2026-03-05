namespace EMAIL.API1.Application.DTOs.Response;

public class ErrorResponse
{
    public string ErrorCode { get; set; } = "";
    public string Message { get; set; } = "";
    public string Service { get; set; } = "";
    public string RequestId { get; set; } = "";
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}