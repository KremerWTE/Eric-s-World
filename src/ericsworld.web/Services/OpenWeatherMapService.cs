using System.Text.Json;
using ericsworld.web.Models;

namespace ericsworld.web.Services;

/// <summary>
/// Weather service implementation using OpenWeatherMap API
/// Free tier: 1,000 calls/day, updates every 10 minutes
/// API Documentation: https://openweathermap.org/current
/// </summary>
public class OpenWeatherMapService : IWeatherService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<OpenWeatherMapService> _logger;
    private readonly HttpClient _httpClient;
    private const string ApiBaseUrl = "https://api.openweathermap.org/data/2.5/weather";

    public OpenWeatherMapService(
        IConfiguration configuration,
        ILogger<OpenWeatherMapService> logger,
        IHttpClientFactory httpClientFactory)
    {
        _configuration = configuration;
        _logger = logger;
        _httpClient = httpClientFactory.CreateClient();
        _httpClient.Timeout = TimeSpan.FromSeconds(10);
    }

    /// <summary>
    /// Gets current weather for configured default location
    /// </summary>
    public async Task<WeatherData?> GetCurrentWeatherAsync()
    {
        var city = _configuration["Weather:City"];
        var stateCode = _configuration["Weather:StateCode"];
        var countryCode = _configuration["Weather:CountryCode"];

        if (string.IsNullOrEmpty(city))
        {
            _logger.LogWarning("Weather city not configured");
            return null;
        }

        return await GetCurrentWeatherAsync(city, stateCode, countryCode);
    }

    /// <summary>
    /// Gets current weather for specific location
    /// </summary>
    public async Task<WeatherData?> GetCurrentWeatherAsync(string city, string? stateCode = null, string? countryCode = null)
    {
        try
        {
            var apiKey = _configuration["Weather:OpenWeatherMapApiKey"];
            if (string.IsNullOrEmpty(apiKey))
            {
                _logger.LogError("OpenWeatherMap API key not configured");
                return null;
            }

            // Build location query
            // Format: "New York,NY,US" or "London,GB"
            var location = city;
            if (!string.IsNullOrEmpty(stateCode))
                location += $",{stateCode}";
            if (!string.IsNullOrEmpty(countryCode))
                location += $",{countryCode}";

            // Build API URL
            var url = $"{ApiBaseUrl}?q={Uri.EscapeDataString(location)}&appid={apiKey}&units=imperial";

            _logger.LogDebug("Fetching weather for: {Location}", location);

            // Call API
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError("OpenWeatherMap API error: {StatusCode} - {Error}",
                    response.StatusCode, errorContent);
                return null;
            }

            var json = await response.Content.ReadAsStringAsync();
            var apiResponse = JsonSerializer.Deserialize<OpenWeatherMapResponse>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (apiResponse == null)
            {
                _logger.LogError("Failed to parse OpenWeatherMap API response");
                return null;
            }

            // Convert API response to WeatherData model
            var weatherData = new WeatherData
            {
                Temperature = Math.Round(apiResponse.Main.Temp, 0),
                Condition = apiResponse.Weather.FirstOrDefault()?.Main ?? "Unknown",
                Description = apiResponse.Weather.FirstOrDefault()?.Description ?? "Unknown",
                Location = $"{apiResponse.Name}, {apiResponse.Sys.Country}",
                IconCode = apiResponse.Weather.FirstOrDefault()?.Icon ?? "",
                Humidity = apiResponse.Main.Humidity,
                WindSpeed = Math.Round(apiResponse.Wind.Speed, 1),
                FetchedAt = DateTime.Now
            };

            _logger.LogInformation("Weather fetched successfully: {Temp}°F, {Condition} in {Location}",
                weatherData.Temperature, weatherData.Condition, weatherData.Location);

            return weatherData;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Network error fetching weather data");
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error fetching weather data");
            return null;
        }
    }

    #region API Response Models

    /// <summary>
    /// OpenWeatherMap API response model
    /// </summary>
    private class OpenWeatherMapResponse
    {
        public WeatherInfo[] Weather { get; set; } = Array.Empty<WeatherInfo>();
        public MainData Main { get; set; } = new();
        public WindData Wind { get; set; } = new();
        public SysData Sys { get; set; } = new();
        public string Name { get; set; } = string.Empty;
    }

    private class WeatherInfo
    {
        public string Main { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
    }

    private class MainData
    {
        public double Temp { get; set; }
        public int Humidity { get; set; }
    }

    private class WindData
    {
        public double Speed { get; set; }
    }

    private class SysData
    {
        public string Country { get; set; } = string.Empty;
    }

    #endregion
}
