using TemperaturStyring.Models;
using Xunit;

namespace XUnitTest
{
    public class HeaterTest
    {
        [Fact]
        public void TurnOnHeater()
        {
            // Arrange
            Heater heater = new Heater();

            // Act
            heater.TurnOnHeater();

            // Assert
            Assert.True(heater.HeaterStatus);
        }

        [Fact]
        public void TurnOffHeater()
        {
            // Arrange
            Heater heater = new Heater();
            heater.TurnOnHeater();

            // Act
            heater.TurnOffHeater();

            // Assert
            Assert.False(heater.HeaterStatus);
        }

        [Fact]
        public void RegulateTurnsHeaterOnBelowDesiredTemperatureWhenWindowIsClosed()
        {
            // Arrange
            Heater heater = new Heater { CurrentTemp = 17 };

            // Act
            heater.Regulate(desiredTemperature: 18, windowIsOpen: false);

            // Assert
            Assert.True(heater.HeaterStatus);
        }

        [Fact]
        public void RegulateTurnsHeaterOffWhenWindowOpensInColdRoom()
        {
            // Arrange
            Heater heater = new Heater { CurrentTemp = 17 };
            heater.TurnOnHeater();

            // Act
            heater.Regulate(desiredTemperature: 18, windowIsOpen: true);

            // Assert
            Assert.False(heater.HeaterStatus);
        }

        [Fact]
        public void RegulateTurnsHeaterOffAtDesiredTemperature()
        {
            // Arrange
            Heater heater = new Heater { CurrentTemp = 18 };
            heater.TurnOnHeater();

            // Act
            heater.Regulate(desiredTemperature: 18, windowIsOpen: false);

            // Assert
            Assert.False(heater.HeaterStatus);
        }

        [Fact]
        public void RegulateTurnsHeaterOffAboveDesiredTemperature()
        {
            // Arrange
            Heater heater = new Heater { CurrentTemp = 19 };
            heater.TurnOnHeater();

            // Act
            heater.Regulate(desiredTemperature: 18, windowIsOpen: false);

            // Assert
            Assert.False(heater.HeaterStatus);
        }
    }
}
