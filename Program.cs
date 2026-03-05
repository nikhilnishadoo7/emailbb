using EMAIL.API1.Application.Interfaces;
using EMAIL.API1.Application.Services;
using EMAIL.API1.Infrastructure.Dapper;
using EMAIL.API1.Infrastructure.Repositories;
using EMAIL.API1.Infrastructure.Messaging;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<EmailRepository>();
builder.Services.AddSingleton<DbConnectionFactory>();

builder.Services.AddHostedService<RabbitMqConsumer>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IEmailService, EmailService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();   