using ericsworld.web.Models;

namespace ericsworld.web.Services;

/// <summary>
/// Interface for calendar operations using Microsoft Graph API
/// </summary>
public interface ICalendarService
{
    /// <summary>
    /// Retrieves calendar events for the specified time window
    /// </summary>
    /// <param name="timeWindow">Time window to query (Today, Next24Hours, Next7Days, etc.)</param>
    /// <param name="userPrincipalName">Optional user email. If null, uses configured default user.</param>
    /// <returns>List of calendar events in the specified time window</returns>
    Task<List<CalendarEvent>> GetEventsAsync(TimeWindow timeWindow, string? userPrincipalName = null);

    /// <summary>
    /// Retrieves calendar events for a custom date range
    /// </summary>
    /// <param name="startDate">Start date/time for the query</param>
    /// <param name="endDate">End date/time for the query</param>
    /// <param name="userPrincipalName">Optional user email. If null, uses configured default user.</param>
    /// <returns>List of calendar events in the specified date range</returns>
    Task<List<CalendarEvent>> GetEventsAsync(DateTime startDate, DateTime endDate, string? userPrincipalName = null);
}
