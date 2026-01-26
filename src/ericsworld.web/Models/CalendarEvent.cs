namespace ericsworld.web.Models;

/// <summary>
/// Represents a calendar event from Microsoft 365
/// Contains essential event information for display
/// </summary>
public class CalendarEvent
{
    /// <summary>
    /// Unique identifier for the event
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Event title/subject
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Event start time in local timezone
    /// </summary>
    public DateTime StartTime { get; set; }

    /// <summary>
    /// Event end time in local timezone
    /// </summary>
    public DateTime EndTime { get; set; }

    /// <summary>
    /// Event start time in UTC
    /// </summary>
    public DateTime StartTimeUtc { get; set; }

    /// <summary>
    /// Event end time in UTC
    /// </summary>
    public DateTime EndTimeUtc { get; set; }

    /// <summary>
    /// Event location (optional)
    /// </summary>
    public string? Location { get; set; }

    /// <summary>
    /// Event organizer name
    /// </summary>
    public string? Organizer { get; set; }

    /// <summary>
    /// Indicates if the event is an all-day event
    /// </summary>
    public bool IsAllDay { get; set; }

    /// <summary>
    /// Event body/description (optional)
    /// </summary>
    public string? Body { get; set; }
}

/// <summary>
/// Time window options for calendar queries
/// </summary>
public enum TimeWindow
{
    /// <summary>
    /// Today's events only (midnight to midnight)
    /// </summary>
    Today,

    /// <summary>
    /// Next 24 hours from current time
    /// </summary>
    Next24Hours,

    /// <summary>
    /// Next 7 days from current date
    /// </summary>
    Next7Days,

    /// <summary>
    /// This week (Monday to Sunday)
    /// </summary>
    ThisWeek
}
