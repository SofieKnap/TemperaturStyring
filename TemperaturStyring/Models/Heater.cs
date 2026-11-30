

namespace TemperaturStyring.Models
{
    public class Heater
    {
        public double CurrentTemp { get; set; }
        public Window WindowStatus { get; private set; }
        public bool HeaterStatus { get; private set; }
        public int HeaterId { get; set; }

        public double GetTemp()
        {
            return CurrentTemp;
        }

        public void TurnOnHeater()
        {
            HeaterStatus = true;
        }

        public void TurnOffHeater()
        {
            HeaterStatus = false;
        }

        public void Regulate(double desiredTemperature, bool windowIsOpen)
        {
            HeaterStatus = ShouldBeOn(CurrentTemp, desiredTemperature, windowIsOpen);
        }

        public static bool ShouldBeOn(
            double currentTemperature, double desiredTemperature, bool windowIsOpen)
        {
            return currentTemperature < desiredTemperature && !windowIsOpen;
        }
    }
}
