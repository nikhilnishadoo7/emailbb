namespace EMAIL.API1.Domain.Entities;

public class EmailLog
{
    public int Id { get; set; }

    public required string ToEmail { get; set; }

    public required string Subject { get; set; }

    public required string Body { get; set; }

    public DateTime SentAt { get; set; }
}