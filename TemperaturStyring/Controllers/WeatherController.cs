using Microsoft.AspNetCore.Mvc;
using TemperaturStyring.Services;

namespace TemperaturStyring.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WeatherController : ControllerBase
    {
        private readonly IWeatherService _weatherService;

        public WeatherController(IWeatherService weatherService)
        {
            _weatherService = weatherService;
        }

        [HttpGet("current")]
        public async Task<ActionResult<CurrentWeatherDto>> GetCurrentWeather([FromQuery] double latitude, [FromQuery] double longitude)
        {
            try
            {
                var weather = await _weatherService.GetCurrentWeatherAsync(latitude, longitude);
                return Ok(weather);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Failed to fetch weather data" });
            }
        }

        [HttpGet("weekly")]
        public async Task<ActionResult<WeeklyWeatherDto>> GetWeeklyWeather([FromQuery] double latitude, [FromQuery] double longitude)
        {
            try
            {
                var weather = await _weatherService.GetWeeklyWeatherAsync(latitude, longitude);
                return Ok(weather);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Failed to fetch weekly weather data" });
            }
        }
    }
}