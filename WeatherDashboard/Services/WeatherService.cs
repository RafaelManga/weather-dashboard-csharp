using System;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;

namespace WeatherDashboard.Services
{
    public class WeatherApiOptions
    {
        public string BaseUrl { get; set; } = string.Empty;
        public string ApiKey { get; set; } = string.Empty;
        public string Units { get; set; } = "metric";
        public string Lang { get; set; } = "pt_br";
    }

    public class CurrentWeatherResult
    {
        public bool Success { get; set; }
        public string? Error { get; set; }
        public string City { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public double Temperature { get; set; }
        public double FeelsLike { get; set; }
        public int Humidity { get; set; }
        public double WindSpeed { get; set; }
    }

    public class ForecastDay
    {
        public DateTime Date { get; set; }
        public double MinTemp { get; set; }
        public double MaxTemp { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
    }

    public class ForecastResult
    {
        public bool Success { get; set; }
        public string? Error { get; set; }
        public string City { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public ForecastDay[] Days { get; set; } = Array.Empty<ForecastDay>();
    }

    public class WeatherService
    {
        private readonly HttpClient _httpClient;
        private readonly WeatherApiOptions _options;

        public WeatherService(IHttpClientFactory httpClientFactory, IOptions<WeatherApiOptions> options)
        {
            _httpClient = httpClientFactory.CreateClient();
            _options = options.Value;
        }

        public async Task<CurrentWeatherResult> GetCurrentWeatherAsync(string city)
        {
            if (string.IsNullOrWhiteSpace(city))
            {
                return new CurrentWeatherResult { Success = false, Error = "Cidade não informada." };
            }

            try
            {
                var url = $"{_options.BaseUrl}/weather?q={Uri.EscapeDataString(city)}&appid={_options.ApiKey}&units={_options.Units}&lang={_options.Lang}";
                var response = await _httpClient.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                {
                    return new CurrentWeatherResult { Success = false, Error = $"Erro da API: {(int)response.StatusCode}" };
                }

                var json = await response.Content.ReadAsStringAsync();
                var jo = JObject.Parse(json);

                return new CurrentWeatherResult
                {
                    Success = true,
                    City = jo.Value<string>("name") ?? string.Empty,
                    Country = jo.SelectToken("sys.country")?.ToString() ?? string.Empty,
                    Description = jo.SelectToken("weather[0].description")?.ToString() ?? string.Empty,
                    Icon = jo.SelectToken("weather[0].icon")?.ToString() ?? string.Empty,
                    Temperature = jo.SelectToken("main.temp")?.Value<double>() ?? 0,
                    FeelsLike = jo.SelectToken("main.feels_like")?.Value<double>() ?? 0,
                    Humidity = jo.SelectToken("main.humidity")?.Value<int>() ?? 0,
                    WindSpeed = jo.SelectToken("wind.speed")?.Value<double>() ?? 0
                };
            }
            catch (Exception ex)
            {
                return new CurrentWeatherResult { Success = false, Error = ex.Message };
            }
        }

        public async Task<ForecastResult> GetFiveDayForecastAsync(string city)
        {
            if (string.IsNullOrWhiteSpace(city))
            {
                return new ForecastResult { Success = false, Error = "Cidade não informada." };
            }

            try
            {
                var url = $"{_options.BaseUrl}/forecast?q={Uri.EscapeDataString(city)}&appid={_options.ApiKey}&units={_options.Units}&lang={_options.Lang}";
                var response = await _httpClient.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                {
                    return new ForecastResult { Success = false, Error = $"Erro da API: {(int)response.StatusCode}" };
                }

                var json = await response.Content.ReadAsStringAsync();
                var jo = JObject.Parse(json);

                var cityName = jo.SelectToken("city.name")?.ToString() ?? string.Empty;
                var country = jo.SelectToken("city.country")?.ToString() ?? string.Empty;

                // Aggregate 3-hour entries to daily min/max and representative description/icon
                var list = jo["list"] as JArray ?? new JArray();
                var grouped = new System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<JToken>>();
                foreach (var item in list)
                {
                    var dt = DateTimeOffset.FromUnixTimeSeconds(item.Value<long>("dt")).Date;
                    var key = dt.ToString("yyyy-MM-dd");
                    if (!grouped.ContainsKey(key)) grouped[key] = new System.Collections.Generic.List<JToken>();
                    grouped[key].Add(item);
                }

                var days = new System.Collections.Generic.List<ForecastDay>();
                foreach (var kv in grouped)
                {
                    var dayItems = kv.Value;
                    double min = double.MaxValue;
                    double max = double.MinValue;
                    string desc = string.Empty;
                    string icon = string.Empty;
                    DateTime date = DateTime.Parse(kv.Key);

                    foreach (var it in dayItems)
                    {
                        var main = it["main"]!;
                        min = Math.Min(min, main.Value<double>("temp_min"));
                        max = Math.Max(max, main.Value<double>("temp_max"));
                        if (string.IsNullOrEmpty(desc))
                        {
                            desc = it.SelectToken("weather[0].description")?.ToString() ?? string.Empty;
                            icon = it.SelectToken("weather[0].icon")?.ToString() ?? string.Empty;
                        }
                    }

                    days.Add(new ForecastDay
                    {
                        Date = date,
                        MinTemp = min == double.MaxValue ? 0 : min,
                        MaxTemp = max == double.MinValue ? 0 : max,
                        Description = desc,
                        Icon = icon
                    });
                }

                // Take next 5 days starting from today
                var sorted = days
                    .OrderBy(d => d.Date)
                    .Where(d => d.Date >= DateTime.Today)
                    .Take(5)
                    .ToArray();

                return new ForecastResult
                {
                    Success = true,
                    City = cityName,
                    Country = country,
                    Days = sorted
                };
            }
            catch (Exception ex)
            {
                return new ForecastResult { Success = false, Error = ex.Message };
            }
        }
    }
}


