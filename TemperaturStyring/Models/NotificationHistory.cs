namespace TemperaturStyring.Models;

public class NotificationHistory
{
    private const int MaximumNotificationsPerRoom = 2;
    private readonly List<Notification> notifications = new();

    public void Add(Notification notification)
    {
        notifications.Insert(0, notification);

        var roomNotifications = notifications
            .Where(item => item.RoomName == notification.RoomName)
            .Skip(MaximumNotificationsPerRoom)
            .ToList();

        foreach (var oldNotification in roomNotifications)
        {
            notifications.Remove(oldNotification);
        }
    }

    public IReadOnlyList<Notification> GetForRoom(string roomName)
    {
        return notifications
            .Where(notification => notification.RoomName == roomName)
            .ToList();
    }

    public IReadOnlyList<Notification> All => notifications.AsReadOnly();
}
