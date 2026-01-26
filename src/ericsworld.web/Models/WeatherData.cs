namespace ericsworld.web.Models;

/// <summary>
/// Weather data model
/// </summary>
public class WeatherData
{
    /// <summary>
    /// Temperature in Fahrenheit
    /// </summary>
    public double Temperature { get; set; }

    /// <summary>
    /// Weather condition (e.g., "Partly Cloudy", "Sunny", "Rainy")
    /// </summary>
    public string Condition { get; set; } = string.Empty;

    /// <summary>
    /// Weather description (more detailed)
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Location name
    /// </summary>
    public string Location { get; set; } = string.Empty;

    /// <summary>
    /// Weather icon code (from API)
    /// </summary>
    public string IconCode { get; set; } = string.Empty;

    /// <summary>
    /// Weather emoji based on condition
    /// </summary>
    public string Emoji => GetWeatherEmoji(Condition, IconCode);

    /// <summary>
    /// Humidity percentage
    /// </summary>
    public int Humidity { get; set; }

    /// <summary>
    /// Wind speed in mph
    /// </summary>
    public double WindSpeed { get; set; }

    /// <summary>
    /// Time data was fetched
    /// </summary>
    public DateTime FetchedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// Gets appropriate emoji for weather condition
    /// </summary>
    private static string GetWeatherEmoji(string condition, string iconCode)
    {
        // Try icon code first (more accurate)
        if (!string.IsNullOrEmpty(iconCode))
        {
            return iconCode.ToLower() switch
            {
                var c when c.StartsWith("01") => "☀️",  // Clear
                var c when c.StartsWith("02") => "⛅",  // Few clouds
                var c when c.StartsWith("03") => "☁️",  // Scattered clouds
                var c when c.StartsWith("04") => "☁️",  // Broken clouds
                var c when c.StartsWith("09") => "🌧️",  // Shower rain
                var c when c.StartsWith("10") => "🌦️",  // Rain
                var c when c.StartsWith("11") => "⛈️",  // Thunderstorm
                var c when c.StartsWith("13") => "❄️",  // Snow
                var c when c.StartsWith("50") => "🌫️",  // Mist
                _ => "🌤️"
            };
        }

        // Fallback to condition text
        var lower = condition.ToLower();
        if (lower.Contains("clear") || lower.Contains("sunny")) return "☀️";
        if (lower.Contains("cloud")) return "☁️";
        if (lower.Contains("rain") || lower.Contains("drizzle")) return "🌧️";
        if (lower.Contains("thunder") || lower.Contains("storm")) return "⛈️";
        if (lower.Contains("snow")) return "❄️";
        if (lower.Contains("fog") || lower.Contains("mist")) return "🌫️";
        if (lower.Contains("wind")) return "💨";

        return "🌤️"; // Default
    }
}
