using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WeatherDashboard.Services;

namespace WeatherDashboard.Pages
{
    public class IndexModel : PageModel
    {
        private readonly WeatherService _weatherService;

        public IndexModel(WeatherService weatherService)
        {
            _weatherService = weatherService;
        }

        [BindProperty(SupportsGet = true)]
        public string? City { get; set; }

        public CurrentWeatherResult? Current { get; private set; }
        public ForecastResult? Forecast { get; private set; }

        public async Task OnGetAsync()
        {
            if (!string.IsNullOrWhiteSpace(City))
            {
                Current = await _weatherService.GetCurrentWeatherAsync(City);
                Forecast = await _weatherService.GetFiveDayForecastAsync(City);
            }
        }

        public async Task<IActionResult> OnPostAsync(string city)
        {
            City = city;
            await OnGetAsync();
            return Page();
        }
    }
}


