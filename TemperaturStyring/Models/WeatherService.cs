using System;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace TemperaturStyring.Services
{
    public interface IWeatherService
    {
        Task<CurrentWeatherDto> GetCurrentWeatherAsync(double latitude, double longitude);
        Task<WeeklyWeatherDto> GetWeeklyWeatherAsync(double latitude, double longitude);
    }

    public class WeatherService : IWeatherService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<WeatherService> _logger;
        private readonly string _apiKey;
        private const string BaseUrl = "https://api.openweathermap.org/data/2.5";

        public WeatherService(HttpClient httpClient, IConfiguration configuration, ILogger<WeatherService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
            _apiKey = configuration["Weather:ApiKey"] ?? throw new ArgumentNullException(nameof(_apiKey), "Weather API key not configured");
        }

        public async Task<CurrentWeatherDto> GetCurrentWeatherAsync(double latitude, double longitude)
        {
            try
            {
                var url = $"{BaseUrl}/weather?lat={latitude}&lon={longitude}&appid={_apiKey}&units=metric";
                var response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var weather = System.Text.Json.JsonSerializer.Deserialize<OpenWeatherMapResponse>(
                    json,
                    new System.Text.Json.JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                return new CurrentWeatherDto
                {
                    Temperature = weather?.Main?.Temp ?? 0,
                    Description = weather?.Weather?[0]?.Description ?? "Unknown",
                    Humidity = weather?.Main?.Humidity ?? 0,
                    WindSpeed = weather?.Wind?.Speed ?? 0,
                    IconUrl = $"https://openweathermap.org/img/wn/{weather?.Weather?[0]?.Icon}@2x.png"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching current weather");
                throw;
            }
        }

        public async Task<WeeklyWeatherDto> GetWeeklyWeatherAsync(double latitude, double longitude)
        {
            try
            {
                // For weekly forecast, use the 5-day forecast endpoint
                var url = $"{BaseUrl}/forecast?lat={latitude}&lon={longitude}&appid={_apiKey}&units=metric";
                var response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var forecast = System.Text.Json.JsonSerializer.Deserialize<OpenWeatherMapForecastResponse>(json);

                var weeklyData = new WeeklyWeatherDto { DailyForecasts = new List<DailyForecastDto>() };

                if (forecast?.List != null)
                {
                    var groupedByDay = forecast.List
                        .GroupBy(f => new DateTime(f.Dt_Txt.Year, f.Dt_Txt.Month, f.Dt_Txt.Day))
                        .Take(7);

                    foreach (var dayGroup in groupedByDay)
                    {
                        var avgTemp = dayGroup.Average(f => f.Main.Temp);
                        var description = dayGroup.FirstOrDefault()?.Weather?[0]?.Description ?? "Unknown";

                        weeklyData.DailyForecasts.Add(new DailyForecastDto
                        {
                            Date = dayGroup.Key,
                            Temperature = avgTemp,
                            Description = description
                        });
                    }
                }

                return weeklyData;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching weekly weather");
                throw;
            }
        }
    }

    // DTOs
    public class CurrentWeatherDto
    {
        public double Temperature { get; set; }
        public string Description { get; set; }
        public int Humidity { get; set; }
        public double WindSpeed { get; set; }
        public string IconUrl { get; set; }
    }

    public class WeeklyWeatherDto
    {
        public List<DailyForecastDto> DailyForecasts { get; set; }
    }

    public class DailyForecastDto
    {
        public DateTime Date { get; set; }
        public double Temperature { get; set; }
        public string Description { get; set; }
    }

    // Internal classes for API responses
    internal class OpenWeatherMapResponse
    {
        public MainData Main { get; set; }
        public WeatherData[] Weather { get; set; }
        public WindData Wind { get; set; }
    }

    internal class OpenWeatherMapForecastResponse
    {
        public List<ForecastItem> List { get; set; }
    }

    internal class ForecastItem
    {
        public DateTime Dt_Txt { get; set; }
        public MainData Main { get; set; }
        public WeatherData[] Weather { get; set; }
    }

    internal class MainData
    {
        public double Temp { get; set; }
        public int Humidity { get; set; }
    }

    internal class WeatherData
    {
        public string Description { get; set; }
        public string Icon { get; set; }
    }

    internal class WindData
    {
        public double Speed { get; set; }
    }
}