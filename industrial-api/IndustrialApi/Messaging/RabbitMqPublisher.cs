using RabbitMQ.Client;
using System.Text;

namespace IndustrialApi.Messaging;

public class RabbitMqPublisher
{
    private readonly ConnectionFactory _factory;

    public RabbitMqPublisher()
    {
        _factory = new ConnectionFactory()
        {
            HostName = "192.168.1.9",
            UserName = "admin1",
            Password = "admin123"
        };
    }

    public void Publish(string message)
    {
        Console.WriteLine("Connecting to RabbitMQ...");

        using var connection = _factory.CreateConnection();

        Console.WriteLine("Connected!");

        using var channel = connection.CreateModel();

        Console.WriteLine("Channel created!");

        channel.QueueDeclare(
            queue: "production-events",
            durable: false,
            exclusive: false,
            autoDelete: false,
            arguments: null);

        Console.WriteLine("Queue declared!");

        var body = Encoding.UTF8.GetBytes(message);

        channel.BasicPublish(
            exchange: "",
            routingKey: "production-events",
            basicProperties: null,
            body: body);

        Console.WriteLine($"[x] Sent: {message}");
    }
}