using TemperaturStyring.Models;
using TemperaturStyring.Controllers;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace XUnitTest;

public class NotificationTests
{
    [Fact]
    public void KeepsMaximumOfTwoNotificationsPerRoom()
    {
        var history = new NotificationHistory();

        history.Add(new Notification("Stue", "Vindu åbnet", DateTime.UtcNow.AddMinutes(-2)));
        history.Add(new Notification("Stue", "Vindu lukket", DateTime.UtcNow.AddMinutes(-1)));
        history.Add(new Notification("Stue", "Vindu åbnet", DateTime.UtcNow));

        Assert.Equal(2, history.GetForRoom("Stue").Count);
    }

    [Fact]
    public void KeepsSeparateMaximumOfTwoNotificationsForEachRoom()
    {
        var history = new NotificationHistory();

        history.Add(new Notification("Stue", "Vindu åbnet", DateTime.UtcNow.AddMinutes(-2)));
        history.Add(new Notification("Stue", "Vindu lukket", DateTime.UtcNow.AddMinutes(-1)));
        history.Add(new Notification("Stue", "Vindu åbnet", DateTime.UtcNow));
        history.Add(new Notification("Køkken", "Vindu åbnet", DateTime.UtcNow.AddMinutes(-1)));
        history.Add(new Notification("Køkken", "Vindu lukket", DateTime.UtcNow));

        Assert.Equal(2, history.GetForRoom("Stue").Count);
        Assert.Equal(2, history.GetForRoom("Køkken").Count);
    }

    [Fact]
    public void PreservesNotificationTimestamp()
    {
        var timestamp = new DateTime(2026, 1, 15, 12, 30, 45, DateTimeKind.Utc);
        var notification = new Notification("Stue", "Vindu åbnet", timestamp);

        Assert.Equal(timestamp, notification.Time);
    }

    [Fact]
    public void NotificationControllerAddsNotificationToHistory()
    {
        var history = new NotificationHistory();
        var controller = new NotificationController(history);

        var result = controller.Add(new NotificationController.NotificationRequest
        {
            RoomName = "Stue",
            Action = "åbnet"
        });

        var response = Assert.IsType<OkObjectResult>(result.Result);
        var notifications = Assert.IsAssignableFrom<IReadOnlyList<Notification>>(response.Value);

        var notification = Assert.Single(notifications);
        Assert.Equal("Stue", notification.RoomName);
        Assert.Equal("åbnet", notification.Action);
    }

    [Fact]
    public void NotificationControllerRejectsMissingRoomOrAction()
    {
        var controller = new NotificationController(new NotificationHistory());

        var result = controller.Add(new NotificationController.NotificationRequest
        {
            RoomName = "Stue"
        });

        var response = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("Room name and action are required.", response.Value);
    }
}
