using Microsoft.AspNetCore.Mvc;
using CoffeeMachineApi.Services;

namespace CoffeeMachineApi.Controllers
{
    [ApiController]
    [Route("")]
    public class CoffeeController : ControllerBase
    {
        private readonly ICoffeeService _coffeeService;

        public CoffeeController(ICoffeeService coffeeService)
        {
            _coffeeService = coffeeService;
        }

        [HttpGet("brew-coffee")]
        public IActionResult BrewCoffee()
        {
            var result = _coffeeService.BrewCoffee();

            if (result.Response == null)
                return StatusCode(result.StatusCode);

            return StatusCode(result.StatusCode, result.Response);
        }
    }
}