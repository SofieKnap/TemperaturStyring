using Microsoft.EntityFrameworkCore;

namespace TemperaturStyring.Models
{
    public class TemperatureReading
    {
        public int TemperatureReadingId { get; set; }
        public int ThermometerId { get; set; }
        public double CurrentTemp { get; set; }
        public double? Co2Ppm { get; set; }
        public DateTime Timestamp { get; set; }

    }
}
