using ericsworld.web.Models;

namespace ericsworld.web.Services;

/// <summary>
/// Interface for weather service
/// </summary>
public interface IWeatherService
{
    /// <summary>
    /// Gets current weather data for configured location
    /// </summary>
    /// <returns>Current weather data</returns>
    Task<WeatherData?> GetCurrentWeatherAsync();

    /// <summary>
    /// Gets current weather data for a specific location
    /// </summary>
    /// <param name="city">City name</param>
    /// <param name="stateCode">State code (US only, optional)</param>
    /// <param name="countryCode">Country code (ISO 3166, optional)</param>
    /// <returns>Current weather data</returns>
    Task<WeatherData?> GetCurrentWeatherAsync(string city, string? stateCode = null, string? countryCode = null);
}
