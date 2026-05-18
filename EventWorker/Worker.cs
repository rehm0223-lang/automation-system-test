using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace EventWorker;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;

    public Worker(ILogger<Worker> logger)
    {
        _logger = logger;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var factory = new ConnectionFactory()
        {
            HostName = "192.168.1.9",
            UserName = "admin",
            Password = "admin123"
        };

        var connection = factory.CreateConnection();

        var channel = connection.CreateModel();

        channel.QueueDeclare(
            queue: "production-events",
            durable: false,
            exclusive: false,
            autoDelete: false,
            arguments: null);

        _logger.LogInformation("Waiting for messages...");

        var consumer = new EventingBasicConsumer(channel);

        consumer.Received += (model, ea) =>
        {
            var body = ea.Body.ToArray();

            var message = Encoding.UTF8.GetString(body);

            _logger.LogInformation($"Received event: {message}");
        };

        channel.BasicConsume(
            queue: "production-events",
            autoAck: true,
            consumer: consumer);

        return Task.CompletedTask;
    }
}