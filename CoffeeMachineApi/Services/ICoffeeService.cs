namespace CoffeeMachineApi.Services
{
    public interface ICoffeeService
    {
        Task<(int StatusCode, object? Response)> BrewCoffeeAsync();
    }
}