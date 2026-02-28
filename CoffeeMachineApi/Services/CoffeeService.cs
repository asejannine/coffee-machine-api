using System.Threading;

namespace CoffeeMachineApi.Services
{
    public class CoffeeService : ICoffeeService
    {
        private int _brewCount = 0;
        private readonly IDateTimeProvider _dateTimeProvider;

        public CoffeeService(IDateTimeProvider dateTimeProvider)
        {
            _dateTimeProvider = dateTimeProvider;
        }

        public (int StatusCode, object? Response) BrewCoffee()
        {
            var now = _dateTimeProvider.Now;

            // April 1st override
            if (now.Month == 4 && now.Day == 1)
            {
                return (418, null);
            }

            var currentCount = Interlocked.Increment(ref _brewCount);

            if (currentCount % 5 == 0)
            {
                return (503, null);
            }

            return (200, new
            {
                message = "Your piping hot coffee is ready",
                prepared = now.ToString("O") // ISO-8601
            });
        }
    }
}