namespace ericsworld.web.Models;

/// <summary>
/// News article model
/// </summary>
public class NewsArticle
{
    /// <summary>
    /// Article headline/title
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Article description/summary
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Source name (e.g., "CNN", "BBC", "Reuters")
    /// </summary>
    public string Source { get; set; } = string.Empty;

    /// <summary>
    /// Article URL
    /// </summary>
    public string Url { get; set; } = string.Empty;

    /// <summary>
    /// Published date/time
    /// </summary>
    public DateTime PublishedAt { get; set; }

    /// <summary>
    /// Article category (e.g., "business", "technology", "sports")
    /// </summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// Image URL (if available)
    /// </summary>
    public string? ImageUrl { get; set; }
}
