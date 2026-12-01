using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TemperaturStyring.Models;

namespace TemperaturStyring.Controllers;

[ApiController]
[Route("api/thermometers/{thermometerId:int}/readings")]
public class TemperatureReadingsController : ControllerBase
{
    private readonly ThermometerDbContext db;
    private readonly IConfiguration configuration;

    public TemperatureReadingsController(
        ThermometerDbContext db,
        IConfiguration configuration)
    {
        this.db = db;
        this.configuration = configuration;
    }

    [HttpPost]
    public async Task<IActionResult> Post(
        int thermometerId,
        [FromBody] TemperatureReadingRequest request,
        [FromHeader(Name = "X-Device-Key")] string? deviceKey,
        CancellationToken cancellationToken)
    {
        string? expectedKey = configuration["DeviceApiKey"];

        if (string.IsNullOrEmpty(expectedKey) ||
            string.IsNullOrEmpty(deviceKey) ||
            !CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(deviceKey),
                Encoding.UTF8.GetBytes(expectedKey)))
        {
            return Unauthorized();
        }

        if (!double.IsFinite(request.Temperature))
        {
            return BadRequest("Temperature must be a finite number.");
        }

        var thermometer = await db.Thermometers
            .SingleOrDefaultAsync(
                item => item.ThermometerId == thermometerId,
                cancellationToken);

        if (thermometer is null)
        {
            return NotFound("Thermometer not found.");
        }

        var reading = new TemperatureReading
        {
            ThermometerId = thermometerId,
            CurrentTemp = request.Temperature,
            Timestamp = DateTime.UtcNow
        };

        db.TemperatureReadings.Add(reading);
        thermometer.CurrentTemp = request.Temperature;

        await db.SaveChangesAsync(cancellationToken);

        return StatusCode(StatusCodes.Status201Created, reading);
    }
}

public record TemperatureReadingRequest(double Temperature);