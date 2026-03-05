using EMAIL.API1.Application.Interfaces;
using EMAIL.API1.Application.Services;
using EMAIL.API1.Infrastructure.Dapper;
using EMAIL.API1.Infrastructure.Repositories;
using EMAIL.API1.Infrastructure.Messaging;
using EMAIL.API1.Middleware;
using EMAIL.API1.Observability;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

SerilogConfig.Configure();
builder.Host.UseSerilog();

builder.Services.AddControllers();

builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<EmailRepository>();
builder.Services.AddSingleton<DbConnectionFactory>();

builder.Services.AddHostedService<RabbitMqConsumer>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseMiddleware<ExceptionMiddleware>();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();