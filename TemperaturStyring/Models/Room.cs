namespace TemperaturStyring.Models
{
    public class Room
    {
        public int RoomId { get; set; }
        public string Name { get; set; } = string.Empty;

        public Heater? Heater { get; set; }
        public Window? Window { get; set; }
        public Thermometer? Thermometer { get; set; }
    }
}