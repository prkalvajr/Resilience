using Microsoft.AspNetCore.Mvc;

namespace HttpResilienceDemo.UnreliableWeatherApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WeatherController : ControllerBase
{
    // Fail 33% of the times.

    [HttpGet]
    public IActionResult Get()
    {
        if (Random.Shared.Next(1, 4) == 1)
        {
            return Ok(new { Temperature = 25, Summary = "Sunny" });
        }

        return StatusCode(500);
    }
}