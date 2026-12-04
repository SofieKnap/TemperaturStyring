using Microsoft.AspNetCore.Mvc;
using TemperaturStyring.Controllers;
using TemperaturStyring.Services;

namespace XUnitTest;

public class WeatherControllerTest
{
    [Fact]
    public async Task GetCurrentWeather_WhenServiceSucceeds_ReturnsWeather()
    {
        var service = new FakeWeatherService
        {
            CurrentWeather = new CurrentWeatherDto
            {
                Temperature = 18.5,
                Description = "clear sky",
                Humidity = 60,
                WindSpeed = 3.2,
                IconUrl = "weather-icon.png"
            }
        };
        var controller = new WeatherController(service);

        var result = await controller.GetCurrentWeather(51.5, -0.1);

        var response = Assert.IsType<OkObjectResult>(result.Result);
        var weather = Assert.IsType<CurrentWeatherDto>(response.Value);
        Assert.Equal(18.5, weather.Temperature);
        Assert.Equal(51.5, service.LastLatitude);
        Assert.Equal(-0.1, service.LastLongitude);
    }

    [Fact]
    public async Task GetCurrentWeather_WhenServiceThrows_ReturnsInternalServerError()
    {
        var service = new FakeWeatherService
        {
            CurrentException = new Exception("Service unavailable")
        };
        var controller = new WeatherController(service);

        var result = await controller.GetCurrentWeather(51.5, -0.1);

        var response = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(500, response.StatusCode);
        Assert.NotNull(response.Value);
    }

    [Fact]
    public async Task GetWeeklyWeather_WhenServiceSucceeds_ReturnsForecast()
    {
        var service = new FakeWeatherService
        {
            WeeklyWeather = new WeeklyWeatherDto
            {
                DailyForecasts =
                [
                    new DailyForecastDto
                    {
                        Date = new DateTime(2026, 12, 4),
                        Temperature = 12.5,
                        Description = "cloudy"
                    }
                ]
            }
        };
        var controller = new WeatherController(service);

        var result = await controller.GetWeeklyWeather(51.5, -0.1);

        var response = Assert.IsType<OkObjectResult>(result.Result);
        var forecast = Assert.IsType<WeeklyWeatherDto>(response.Value);
        Assert.Single(forecast.DailyForecasts);
        Assert.Equal(51.5, service.LastLatitude);
        Assert.Equal(-0.1, service.LastLongitude);
    }

    [Fact]
    public async Task GetWeeklyWeather_WhenServiceThrows_ReturnsInternalServerError()
    {
        var service = new FakeWeatherService
        {
            WeeklyException = new Exception("Service unavailable")
        };
        var controller = new WeatherController(service);

        var result = await controller.GetWeeklyWeather(51.5, -0.1);

        var response = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(500, response.StatusCode);
        Assert.NotNull(response.Value);
    }

    private sealed class FakeWeatherService : IWeatherService
    {
        public CurrentWeatherDto CurrentWeather { get; set; } = new()
        {
            Description = string.Empty,
            IconUrl = string.Empty
        };

        public WeeklyWeatherDto WeeklyWeather { get; set; } = new()
        {
            DailyForecasts = []
        };

        public Exception? CurrentException { get; set; }
        public Exception? WeeklyException { get; set; }

        public double LastLatitude { get; private set; }
        public double LastLongitude { get; private set; }

        public Task<CurrentWeatherDto> GetCurrentWeatherAsync(
            double latitude,
            double longitude)
        {
            LastLatitude = latitude;
            LastLongitude = longitude;

            return CurrentException is not null
                ? Task.FromException<CurrentWeatherDto>(CurrentException)
                : Task.FromResult(CurrentWeather);
        }

        public Task<WeeklyWeatherDto> GetWeeklyWeatherAsync(
            double latitude,
            double longitude)
        {
            LastLatitude = latitude;
            LastLongitude = longitude;

            return WeeklyException is not null
                ? Task.FromException<WeeklyWeatherDto>(WeeklyException)
                : Task.FromResult(WeeklyWeather);
        }
    }
}