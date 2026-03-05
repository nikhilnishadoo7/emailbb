namespace EMAIL.API1.Application.DTOs.Response;

public class SuccessResponse<T>
{
    public string Status { get; set; } = "SUCCESS";
    public string Message { get; set; } = "";
    public string Service { get; set; } = "email-service";
    public string RequestId { get; set; } = "";
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public T? Data { get; set; }
}