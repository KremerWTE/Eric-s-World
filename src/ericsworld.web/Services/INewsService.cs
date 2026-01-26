using ericsworld.web.Models;

namespace ericsworld.web.Services;

/// <summary>
/// Interface for news service
/// </summary>
public interface INewsService
{
    /// <summary>
    /// Gets top headlines from configured sources
    /// </summary>
    /// <param name="count">Number of articles to retrieve (default 10)</param>
    /// <returns>List of news articles</returns>
    Task<List<NewsArticle>> GetTopHeadlinesAsync(int count = 10);

    /// <summary>
    /// Gets headlines by category
    /// </summary>
    /// <param name="category">Category (business, technology, sports, etc.)</param>
    /// <param name="count">Number of articles to retrieve</param>
    /// <returns>List of news articles</returns>
    Task<List<NewsArticle>> GetHeadlinesByCategoryAsync(string category, int count = 10);
}
