using System;
using System.Threading.Tasks;
using Xunit;
using Moq;
using CoffeeMachineApi.Services;

namespace CoffeeMachineApi.Tests
{
    public class CoffeeServiceTests
    {
        [Fact]
        public async Task Fifth_Call_Returns_503()
        {
            var mockClock = new Mock<IDateTimeProvider>();
            mockClock.Setup(x => x.Now).Returns(new DateTime(2025, 2, 3, 10, 0, 0));

            var mockWeather = new Mock<IWeatherService>();
            mockWeather.Setup(w => w.GetCurrentTemperatureAsync()).ReturnsAsync(25);

            var service = new CoffeeService(mockClock.Object, mockWeather.Object);

            // First 4 calls
            for (int i = 1; i <= 4; i++)
            {
                await service.BrewCoffeeAsync();
            }

            // Fifth call
            var result = await service.BrewCoffeeAsync();

            Assert.Equal(503, result.StatusCode);
            Assert.Null(result.Response);
        }

        [Fact]
        public async Task April_First_Returns_418()
        {
            var mockClock = new Mock<IDateTimeProvider>();
            mockClock.Setup(x => x.Now).Returns(new DateTime(2025, 4, 1, 10, 0, 0));

            var mockWeather = new Mock<IWeatherService>();
            mockWeather.Setup(w => w.GetCurrentTemperatureAsync()).ReturnsAsync(25);

            var service = new CoffeeService(mockClock.Object, mockWeather.Object);

            var result = await service.BrewCoffeeAsync();

            Assert.Equal(418, result.StatusCode);
            Assert.Null(result.Response);
        }
    }
}