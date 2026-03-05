using Dapper;
using EMAIL.API1.Application.DTOs.Request;
using EMAIL.API1.Infrastructure.Dapper;

namespace EMAIL.API1.Infrastructure.Repositories;

public class EmailRepository
{
    private readonly DbConnectionFactory _factory;

    public EmailRepository(DbConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task SaveEmailLog(SendOtpRequest request)
    {
        var sql = @"INSERT INTO EmailLogs(ToEmail,Subject,Body,SentAt)
                    VALUES(@ToEmail,@Subject,@Body,GETDATE())";

        using var conn = _factory.CreateConnection();
        await conn.ExecuteAsync(sql, request);
    }
}