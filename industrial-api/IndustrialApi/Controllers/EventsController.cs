using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using IndustrialApi.Messaging;

namespace IndustrialApi.Controllers;

[ApiController]
[Route("api/events")]
public class EventsController : ControllerBase
{
    private readonly RabbitMqPublisher _publisher;

    public EventsController()
    {
        _publisher = new RabbitMqPublisher();
    }

    [HttpPost]
    public IActionResult ReceiveEvent([FromBody] object data)
    {
        Console.WriteLine("========== EVENT RECEIVED ==========");

        try
        {
            var json = JsonConvert.SerializeObject(data);

            Console.WriteLine($"Received: {json}");

            _publisher.Publish(json);

            Console.WriteLine("Published to RabbitMQ");

            return Ok(new
            {
                message = "Event published"
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine("ERROR:");
            Console.WriteLine(ex.ToString());

            return StatusCode(500, ex.Message);
        }
    }
}