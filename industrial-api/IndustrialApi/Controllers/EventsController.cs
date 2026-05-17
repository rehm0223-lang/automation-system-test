using Microsoft.AspNetCore.Mvc;

namespace IndustrialApi.Controllers;

[ApiController]
[Route("api/events")]
public class EventsController : ControllerBase
{
    [HttpPost]
    public IActionResult ReceiveEvent([FromBody] object data)
    {
        Console.WriteLine(data);

        return Ok();
    }
}