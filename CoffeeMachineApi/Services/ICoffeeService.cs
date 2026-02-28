namespace CoffeeMachineApi.Services
{
    public interface ICoffeeService
    {
        (int StatusCode, object? Response) BrewCoffee();
    }
}