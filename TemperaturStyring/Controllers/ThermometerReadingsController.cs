using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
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

    [Authorize]
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TemperatureReadingDto>>> Get(
    int thermometerId,
    CancellationToken cancellationToken)
    {
        var exists = await db.Thermometers
            .AnyAsync(t => t.ThermometerId == thermometerId, cancellationToken);

        if (!exists)
        {
            return NotFound("Thermometer not found.");
        }

        var readings = await db.TemperatureReadings
            .AsNoTracking()
            .Where(r => r.ThermometerId == thermometerId)
            .OrderByDescending(r => r.Timestamp)
            .Take(200)
            .Select(r => new TemperatureReadingDto(r.Timestamp, r.CurrentTemp))
            .ToListAsync(cancellationToken);

        readings.Reverse();
        return Ok(readings);
    }

    public record TemperatureReadingDto(DateTime Timestamp, double Temperature);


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