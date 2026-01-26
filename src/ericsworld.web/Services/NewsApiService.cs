using System.Text.Json;
using ericsworld.web.Models;

namespace ericsworld.web.Services;

/// <summary>
/// News service implementation using NewsAPI.org
/// Free tier: 100 requests/day, no commercial use
/// API Documentation: https://newsapi.org/docs
/// Alternative: Use RSS feeds for unlimited access
/// </summary>
public class NewsApiService : INewsService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<NewsApiService> _logger;
    private readonly HttpClient _httpClient;
    private const string ApiBaseUrl = "https://newsapi.org/v2";

    public NewsApiService(
        IConfiguration configuration,
        ILogger<NewsApiService> logger,
        IHttpClientFactory httpClientFactory)
    {
        _configuration = configuration;
        _logger = logger;
        _httpClient = httpClientFactory.CreateClient();
        _httpClient.Timeout = TimeSpan.FromSeconds(10);
    }

    /// <summary>
    /// Gets top headlines
    /// </summary>
    public async Task<List<NewsArticle>> GetTopHeadlinesAsync(int count = 10)
    {
        var country = _configuration["News:Country"] ?? "us";
        var category = _configuration["News:DefaultCategory"];

        return await FetchHeadlinesAsync(country, category, count);
    }

    /// <summary>
    /// Gets headlines by category
    /// </summary>
    public async Task<List<NewsArticle>> GetHeadlinesByCategoryAsync(string category, int count = 10)
    {
        var country = _configuration["News:Country"] ?? "us";
        return await FetchHeadlinesAsync(country, category, count);
    }

    /// <summary>
    /// Internal method to fetch headlines from NewsAPI
    /// </summary>
    private async Task<List<NewsArticle>> FetchHeadlinesAsync(string country, string? category, int count)
    {
        try
        {
            var apiKey = _configuration["News:NewsApiKey"];
            if (string.IsNullOrEmpty(apiKey))
            {
                _logger.LogWarning("NewsAPI key not configured, returning mock data");
                return GetMockNews();
            }

            // Build API URL
            var url = $"{ApiBaseUrl}/top-headlines?country={country}&pageSize={count}&apiKey={apiKey}";

            if (!string.IsNullOrEmpty(category))
            {
                url += $"&category={category}";
            }

            _logger.LogDebug("Fetching news: country={Country}, category={Category}, count={Count}",
                country, category ?? "all", count);

            // Call API
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError("NewsAPI error: {StatusCode} - {Error}",
                    response.StatusCode, errorContent);
                return GetMockNews();
            }

            var json = await response.Content.ReadAsStringAsync();
            var apiResponse = JsonSerializer.Deserialize<NewsApiResponse>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (apiResponse == null || apiResponse.Articles == null)
            {
                _logger.LogError("Failed to parse NewsAPI response");
                return GetMockNews();
            }

            // Convert API response to NewsArticle models
            var articles = apiResponse.Articles
                .Where(a => !string.IsNullOrEmpty(a.Title))
                .Select(a => new NewsArticle
                {
                    Title = a.Title,
                    Description = a.Description ?? "",
                    Source = a.Source?.Name ?? "Unknown",
                    Url = a.Url ?? "",
                    PublishedAt = a.PublishedAt,
                    Category = category ?? "general",
                    ImageUrl = a.UrlToImage
                })
                .ToList();

            _logger.LogInformation("Fetched {ArticleCount} news articles", articles.Count);

            return articles;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Network error fetching news");
            return GetMockNews();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error fetching news");
            return GetMockNews();
        }
    }

    /// <summary>
    /// Returns mock news data for fallback/testing
    /// </summary>
    private List<NewsArticle> GetMockNews()
    {
        return new List<NewsArticle>
        {
            new() { Title = "Breaking: Market trends continue upward", Source = "Financial Times", PublishedAt = DateTime.Now.AddHours(-1) },
            new() { Title = "Tech sector shows strong growth in Q4", Source = "Tech News", PublishedAt = DateTime.Now.AddHours(-2) },
            new() { Title = "Sports: Local team wins championship", Source = "ESPN", PublishedAt = DateTime.Now.AddHours(-3) },
            new() { Title = "Weather alert: Clear skies expected through weekend", Source = "Weather Channel", PublishedAt = DateTime.Now.AddHours(-4) },
            new() { Title = "Science: New breakthrough in renewable energy", Source = "Science Daily", PublishedAt = DateTime.Now.AddHours(-5) },
            new() { Title = "Politics: Summit concludes with agreements", Source = "Reuters", PublishedAt = DateTime.Now.AddHours(-6) },
            new() { Title = "Entertainment: Award show announces nominees", Source = "Variety", PublishedAt = DateTime.Now.AddHours(-7) },
            new() { Title = "Health: Study reveals benefits of exercise", Source = "Health Magazine", PublishedAt = DateTime.Now.AddHours(-8) }
        };
    }

    #region API Response Models

    /// <summary>
    /// NewsAPI response model
    /// </summary>
    private class NewsApiResponse
    {
        public string Status { get; set; } = string.Empty;
        public int TotalResults { get; set; }
        public ArticleData[] Articles { get; set; } = Array.Empty<ArticleData>();
    }

    private class ArticleData
    {
        public SourceData? Source { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Url { get; set; }
        public string? UrlToImage { get; set; }
        public DateTime PublishedAt { get; set; }
    }

    private class SourceData
    {
        public string? Name { get; set; }
    }

    #endregion
}
