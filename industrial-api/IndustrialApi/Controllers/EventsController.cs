using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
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
    public IActionResult ReceiveEvent([FromBody] JsonElement data)
    {
        try
        {
            var json = data.GetRawText();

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
            Console.WriteLine(ex);

            return StatusCode(500, ex.Message);
        }
    }
}