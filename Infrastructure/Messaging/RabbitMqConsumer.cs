using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;
using EMAIL.API1.Application.DTOs.Request;
using EMAIL.API1.Application.Interfaces;

namespace EMAIL.API1.Infrastructure.Messaging;

public class RabbitMqConsumer : BackgroundService
{
    private readonly IServiceProvider _provider;
    private readonly IConfiguration _config;

    public RabbitMqConsumer(IServiceProvider provider, IConfiguration config)
    {
        _provider = provider;
        _config = config;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var host = _config["RabbitMQ:Host"] ?? "localhost";
        var queue = _config["RabbitMQ:Queue"] ?? "mail_queue";

        var factory = new RabbitMQ.Client.ConnectionFactory()
        {
            HostName = host
        };

        var connection = factory.CreateConnection();
        var channel = connection.CreateModel();

        channel.QueueDeclare(queue, false, false, false);

        var consumer = new EventingBasicConsumer(channel);

        consumer.Received += async (sender, ea) =>
        {
            var body = ea.Body.ToArray();
            var message = Encoding.UTF8.GetString(body);

            var emailRequest = JsonSerializer.Deserialize<SendOtpRequest>(message);

            if (emailRequest == null)
                return;

            using var scope = _provider.CreateScope();
            var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

            // ✅ Correct
            await emailService.SendOtpAsync(emailRequest.Email);
        };

        channel.BasicConsume(queue, true, consumer);

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }
}