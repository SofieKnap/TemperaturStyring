using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TemperaturStyring.Controllers;
using TemperaturStyring.Models;

namespace XUnitTest;

public class RoomControllerTest
{
    [Fact]
    public void Get_ReturnsAllRooms()
    {
        using var context = CreateContext();
        context.Rooms.AddRange(
            new Room { Name = "Kitchen" },
            new Room { Name = "Bedroom" });
        context.SaveChanges();

        var result = CreateController(context).Get();

        var response = Assert.IsType<OkObjectResult>(result.Result);
        var rooms = Assert.IsType<List<Room>>(response.Value);
        Assert.Equal(2, rooms.Count);
    }

    [Fact]
    public void GetById_WhenRoomExists_ReturnsRoom()
    {
        using var context = CreateContext();
        var room = new Room { Name = "Kitchen" };
        context.Rooms.Add(room);
        context.SaveChanges();

        var result = CreateController(context).GetById(room.RoomId);

        var response = Assert.IsType<OkObjectResult>(result.Result);
        var returnedRoom = Assert.IsType<Room>(response.Value);
        Assert.Equal(room.RoomId, returnedRoom.RoomId);
        Assert.Equal("Kitchen", returnedRoom.Name);
    }

    [Fact]
    public void GetById_WhenRoomDoesNotExist_ReturnsNotFound()
    {
        using var context = CreateContext();

        var result = CreateController(context).GetById(123);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public void Add_WithValidName_CreatesRoom()
    {
        using var context = CreateContext();

        var result = CreateController(context).Add(new Room { Name = "Kitchen" });

        var response = Assert.IsType<CreatedAtActionResult>(result.Result);
        var createdRoom = Assert.IsType<Room>(response.Value);
        Assert.Equal("Kitchen", createdRoom.Name);
        Assert.Equal(createdRoom.RoomId, response.RouteValues!["id"]);
        Assert.Single(context.Rooms);
    }

    [Fact]
    public void Add_WithBlankName_ReturnsBadRequest()
    {
        using var context = CreateContext();

        var result = CreateController(context).Add(new Room { Name = " " });

        var response = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("Room name is required.", response.Value);
        Assert.Empty(context.Rooms);
    }

    [Fact]
    public void Update_WhenRoomExists_ChangesName()
    {
        using var context = CreateContext();
        var room = new Room { Name = "Old name" };
        context.Rooms.Add(room);
        context.SaveChanges();

        var result = CreateController(context).Update(
            room.RoomId,
            new Room { Name = "New name" });

        var response = Assert.IsType<OkObjectResult>(result.Result);
        var updatedRoom = Assert.IsType<Room>(response.Value);
        Assert.Equal("New name", updatedRoom.Name);
    }

    [Fact]
    public void Update_WhenRoomDoesNotExist_ReturnsNotFound()
    {
        using var context = CreateContext();

        var result = CreateController(context).Update(
            123,
            new Room { Name = "Kitchen" });

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public void Delete_WhenRoomExistsAndHasNoDevices_DeletesRoom()
    {
        using var context = CreateContext();
        var room = new Room { Name = "Kitchen" };
        context.Rooms.Add(room);
        context.SaveChanges();

        var result = CreateController(context).Delete(room.RoomId);

        Assert.IsType<OkObjectResult>(result.Result);
        Assert.Empty(context.Rooms);
    }

    [Fact]
    public void Delete_WhenRoomDoesNotExist_ReturnsNotFound()
    {
        using var context = CreateContext();

        var result = CreateController(context).Delete(123);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public void Delete_WhenRoomHasAHeater_ReturnsConflict()
    {
        using var context = CreateContext();
        var room = new Room
        {
            Name = "Kitchen",
            Heater = new Heater { CurrentTemp = 18 }
        };
        context.Rooms.Add(room);
        context.SaveChanges();

        var result = CreateController(context).Delete(room.RoomId);

        var response = Assert.IsType<ConflictObjectResult>(result.Result);
        Assert.Equal(
            "Cannot delete a room with connected devices.",
            response.Value);
    }

    private static RoomController CreateController(ThermometerDbContext context)
    {
        return new RoomController(new RoomRepositoryDatabaseEF(context));
    }

    private static ThermometerDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ThermometerDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ThermometerDbContext(options);
    }
}