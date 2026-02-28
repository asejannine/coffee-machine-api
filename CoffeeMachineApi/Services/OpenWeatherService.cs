using System.Text.Json;

namespace CoffeeMachineApi.Services
{
    public class OpenWeatherService : IWeatherService
    {
        private readonly HttpClient _httpClient;

        public OpenWeatherService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<double> GetCurrentTemperatureAsync()
        {
            // Example: Replace with your city and API key
            var response = await _httpClient.GetAsync(
                "https://api.openweathermap.org/data/2.5/weather?q=Manila&appid=YOUR_API_KEY&units=metric");

            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(content);
            var temp = doc.RootElement
                          .GetProperty("main")
                          .GetProperty("temp")
                          .GetDouble();

            return temp;
        }
    }
}