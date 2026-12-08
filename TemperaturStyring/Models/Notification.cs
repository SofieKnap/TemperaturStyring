namespace TemperaturStyring.Models;

public class Notification
{
    public double CurrentTemp { get; set; }

    // public Co2status Co2Status { get; set; }

    public DateTime Time { get; set; }
    public bool WindowStatus { get; set; }
    public bool HeatingStatus { get; set; }


}
