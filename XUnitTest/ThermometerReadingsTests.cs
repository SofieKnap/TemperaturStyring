using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TemperaturStyring.Controllers;
using TemperaturStyring.Models;

namespace XUnitTest;

public class ThermometerReadingsTests
{
    private const string DeviceKey = "test-device-key";

    [Fact]
    public async Task Get_WhenThermometerExists_ReturnsReadingsInTimestampOrder()
    {
        using var context = CreateContext();
        var thermometer = AddThermometer(context);
        var olderTimestamp = DateTime.UtcNow.AddMinutes(-2);
        var newerTimestamp = DateTime.UtcNow.AddMinutes(-1);

        context.TemperatureReadings.AddRange(
            new TemperatureReading
            {
                ThermometerId = thermometer.ThermometerId,
                CurrentTemp = 22,
                Timestamp = newerTimestamp
            },
            new TemperatureReading
            {
                ThermometerId = thermometer.ThermometerId,
                CurrentTemp = 20,
                Timestamp = olderTimestamp
            });
        await context.SaveChangesAsync();

        var result = await CreateController(context).Get(
            thermometer.ThermometerId, CancellationToken.None);

        var response = Assert.IsType<OkObjectResult>(result.Result);
        var readings = Assert.IsAssignableFrom<
            IReadOnlyList<TemperatureReadingsController.TemperatureReadingDto>>(
                response.Value);

        Assert.Equal(2, readings.Count);
        Assert.Equal(olderTimestamp, readings[0].Timestamp);
        Assert.Equal(newerTimestamp, readings[1].Timestamp);
    }

    [Fact]
    public async Task Get_WhenThermometerDoesNotExist_ReturnsNotFound()
    {
        using var context = CreateContext();

        var result = await CreateController(context).Get(123, CancellationToken.None);

        var response = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.Equal("Thermometer not found.", response.Value);
    }

    [Fact]
    public async Task Get_WhenNoReadings_ReturnsEmptyList()
    {
        using var context = CreateContext();
        var thermometer = AddThermometer(context);
        var result = await CreateController(context).Get(
            thermometer.ThermometerId, CancellationToken.None);
        var response = Assert.IsType<OkObjectResult>(result.Result);
        var readings = Assert.IsAssignableFrom<
            IReadOnlyList<TemperatureReadingsController.TemperatureReadingDto>>(
                response.Value);
        Assert.Empty(readings);
    }
    [Fact]
    public async Task Post_WithUnknownThermometerId_ReturnsNotFound()
    {
        using var context = CreateContext();
        var result = await CreateController(context).Post(
            999,
            new TemperatureReadingRequest(21),
            DeviceKey,
            CancellationToken.None);
        var response = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Thermometer not found.", response.Value);
    }

    [Fact]
    public async Task Post_WithMissingDeviceKey_ReturnsUnauthorized()
    {
        using var context = CreateContext();
        var thermometer = AddThermometer(context);
        var result = await CreateController(context).Post(
            thermometer.ThermometerId,
            new TemperatureReadingRequest(21),
            null,
            CancellationToken.None);
        Assert.IsType<UnauthorizedResult>(result);
    }

    [Fact]
    public async Task Post_WithIncorrectDeviceKey_ReturnsUnauthorized()
    {
        using var context = CreateContext();
        var thermometer = AddThermometer(context);

        var result = await CreateController(context).Post(
            thermometer.ThermometerId,
            new TemperatureReadingRequest(21),
            "incorrect-key",
            CancellationToken.None);

        Assert.IsType<UnauthorizedResult>(result);
    }

    [Fact]
    public async Task Post_WithNonFiniteTemperature_ReturnsBadRequest()
    {
        using var context = CreateContext();
        var thermometer = AddThermometer(context);

        var result = await CreateController(context).Post(
            thermometer.ThermometerId,
            new TemperatureReadingRequest(double.NaN),
            DeviceKey,
            CancellationToken.None);

        Assert.IsType<BadRequestObjectResult>(result);
        Assert.Empty(context.TemperatureReadings);
    }

    [Fact]
    public async Task Post_WithNegativeCo2_ReturnsBadRequest()
    {
        using var context = CreateContext();
        var thermometer = AddThermometer(context);

        var result = await CreateController(context).Post(
            thermometer.ThermometerId,
            new TemperatureReadingRequest(21, -1),
            DeviceKey,
            CancellationToken.None);

        Assert.IsType<BadRequestObjectResult>(result);
        Assert.Empty(context.TemperatureReadings);
    }

    [Fact]
    public async Task Post_WithValidRequest_SavesReadingAndUpdatesThermometer()
    {
        using var context = CreateContext();
        var thermometer = AddThermometer(context);

        var result = await CreateController(context).Post(
            thermometer.ThermometerId,
            new TemperatureReadingRequest(21.5, 450),
            DeviceKey,
            CancellationToken.None);

        var response = Assert.IsType<ObjectResult>(result);
        Assert.Equal(StatusCodes.Status201Created, response.StatusCode);

        var savedReading = await context.TemperatureReadings.SingleAsync();
        Assert.Equal(thermometer.ThermometerId, savedReading.ThermometerId);
        Assert.Equal(21.5, savedReading.CurrentTemp);
        Assert.Equal(450, savedReading.Co2Ppm);

        var updatedThermometer = await context.Thermometers
            .SingleAsync(t => t.ThermometerId == thermometer.ThermometerId);
        Assert.Equal(21.5, updatedThermometer.CurrentTemp);
    }

    private static Thermometer AddThermometer(ThermometerDbContext context)
    {
        var thermometer = new Thermometer();
        context.Thermometers.Add(thermometer);
        context.SaveChanges();
        return thermometer;
    }

    private static TemperatureReadingsController CreateController(
        ThermometerDbContext context)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["DeviceApiKey"] = DeviceKey
            })
            .Build();

        return new TemperatureReadingsController(context, configuration);
    }

    private static ThermometerDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ThermometerDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ThermometerDbContext(options);
    }
}