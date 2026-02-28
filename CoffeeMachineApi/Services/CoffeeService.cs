using System.Threading;

namespace CoffeeMachineApi.Services
{
    public class CoffeeService : ICoffeeService
    {
        private int _brewCount = 0;

        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IWeatherService _weatherService;

        public CoffeeService(
            IDateTimeProvider dateTimeProvider,
            IWeatherService weatherService)
        {
            _dateTimeProvider = dateTimeProvider;
            _weatherService = weatherService;
        }

        public async Task<(int StatusCode, object? Response)> BrewCoffeeAsync()
        {
            var now = _dateTimeProvider.Now;

            // Requirement #3 - April 1st override
            if (now.Month == 4 && now.Day == 1)
            {
                return (418, null);
            }

            // Thread-safe increment
            var currentCount = Interlocked.Increment(ref _brewCount);

            // Requirement #2 - Every 5th call
            if (currentCount % 5 == 0)
            {
                return (503, null);
            }

            double temperature;

            try
            {
                temperature = await _weatherService.GetCurrentTemperatureAsync();
            }
            catch
            {
                // If weather service fails, default to hot coffee
                temperature = 0;
            }

            var message = temperature > 30
                ? "Your refreshing iced coffee is ready"
                : "Your piping hot coffee is ready";

            return (200, new
            {
                message,
                prepared = now.ToString("O") // ISO-8601
            });
        }
    }
}