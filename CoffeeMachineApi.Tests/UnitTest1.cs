using Xunit;
using Moq;
using CoffeeMachineApi.Services;

namespace CoffeeMachineApi.Tests
{
    public class CoffeeServiceTests
    {
        [Fact]
        public void Fifth_Call_Returns_503()
        {
            var mockClock = new Mock<IDateTimeProvider>();
            mockClock.Setup(x => x.Now)
                     .Returns(new DateTimeOffset(2025, 2, 3, 10, 0, 0, TimeSpan.Zero));

            var service = new CoffeeService(mockClock.Object);

            for (int i = 1; i <= 4; i++)
                service.BrewCoffee();

            var result = service.BrewCoffee();

            Assert.Equal(503, result.StatusCode);
        }

        [Fact]
        public void April_First_Returns_418()
        {
            var mockClock = new Mock<IDateTimeProvider>();
            mockClock.Setup(x => x.Now)
                     .Returns(new DateTimeOffset(2025, 4, 1, 10, 0, 0, TimeSpan.Zero));

            var service = new CoffeeService(mockClock.Object);

            var result = service.BrewCoffee();

            Assert.Equal(418, result.StatusCode);
        }
    }
}