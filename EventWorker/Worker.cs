using System.Text;
using System.Text.Json;
using EventWorker.Data;
using EventWorker.Models;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace EventWorker;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IServiceScopeFactory _scopeFactory;

    public Worker(
        ILogger<Worker> logger,
        IServiceScopeFactory scopeFactory)
    {
        _logger = logger;
        _scopeFactory = scopeFactory;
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
            try
            {
                var body = ea.Body.ToArray();

                var message = Encoding.UTF8.GetString(body);

                _logger.LogInformation($"Received: {message}");

                var productionEvent =
                    JsonSerializer.Deserialize<ProductionEvent>(message);

                if (productionEvent == null)
                    return;

                using var scope = _scopeFactory.CreateScope();

                var db = scope.ServiceProvider
                    .GetRequiredService<AppDbContext>();

                db.ProductionEvents.Add(productionEvent);

                db.SaveChanges();

                _logger.LogInformation("Event saved to SQL Server");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
            }
        };

        channel.BasicConsume(
            queue: "production-events",
            autoAck: true,
            consumer: consumer);

        return Task.CompletedTask;
    }
}