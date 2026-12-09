namespace TemperaturStyring.Models;

public class Notification
{
    public string RoomName { get; init; }
    public string Action { get; init; }
    public DateTime Time { get; init; }

    public double CurrentTemp { get; set; }
    public bool WindowStatus { get; set; }
    public bool HeatingStatus { get; set; }
    public string? Email { get; set; }

    public Notification(string roomName, string action, DateTime time)
    {
        RoomName = roomName;
        Action = action;
        Time = time;
    }
}
