using System.Text;
using Newtonsoft.Json;
using PlcSimulator.Models;

namespace PlcSimulator;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IHttpClientFactory _httpClientFactory;

    public Worker(ILogger<Worker> logger, IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
        _httpClientFactory = httpClientFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var random = new Random();

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var productionEvent = new ProductionEvent
                {
                    Line = "API Inspection Line",
                    Machine = "LaserGauge01",

                    Temperature = Math.Round(random.NextDouble() * 50 + 50, 2),

                    Pressure = Math.Round(random.NextDouble() * 80 + 80, 2),

                    Speed = Math.Round(random.NextDouble() * 20 + 30, 2),

                    Status = random.Next(1, 10) == 1
                        ? "ERROR"
                        : "RUNNING",

                    Timestamp = DateTime.UtcNow
                };

                var json =
                    JsonConvert.SerializeObject(productionEvent);

                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var client = _httpClientFactory.CreateClient();

                var response = await client.PostAsync("http://localhost:5000/api/events", content, stoppingToken);

                _logger.LogInformation("Event sent: {event}", json);

                _logger.LogInformation("Response: {status}", response.StatusCode);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending simulated event");
            }

            await Task.Delay(3000, stoppingToken);
        }
    }

    }
