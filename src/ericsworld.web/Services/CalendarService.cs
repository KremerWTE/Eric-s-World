using ericsworld.web.Models;
using Microsoft.Graph;
using Microsoft.Graph.Models;

namespace ericsworld.web.Services;

/// <summary>
/// Service for retrieving calendar events from Microsoft 365 via Microsoft Graph API
/// </summary>
/// <remarks>
/// Microsoft Graph API Calendar Operations:
///
/// Endpoint: GET /users/{userId}/calendar/calendarView
/// - calendarView provides a flattened list of events in a date range
/// - Automatically expands recurring events into individual instances
/// - Returns events sorted by start time
///
/// Query Parameters:
/// - startDateTime: Start of the time window (ISO 8601 format with timezone)
/// - endDateTime: End of the time window (ISO 8601 format with timezone)
/// - $select: Specific properties to retrieve (reduces response size)
/// - $orderby: Sort order (default: start/dateTime asc)
///
/// Authentication:
/// - Requires "Calendars.Read" or "Calendars.ReadWrite" permission
/// - Uses app-only authentication (client credentials flow)
/// - Access token automatically included in Authorization header by Graph SDK
///
/// Timezone Handling:
/// - Graph API returns times in the specified timezone or UTC
/// - All times are converted to local timezone for display
/// - UTC times are preserved for reference
/// </remarks>
public class CalendarService : ICalendarService
{
    private readonly IGraphClientProvider _graphClientProvider;
    private readonly IConfiguration _configuration;
    private readonly ILogger<CalendarService> _logger;

    public CalendarService(
        IGraphClientProvider graphClientProvider,
        IConfiguration configuration,
        ILogger<CalendarService> logger)
    {
        _graphClientProvider = graphClientProvider;
        _configuration = configuration;
        _logger = logger;
    }

    /// <summary>
    /// Retrieves calendar events for the specified time window
    /// </summary>
    /// <param name="timeWindow">Time window to query</param>
    /// <param name="userPrincipalName">Optional user email</param>
    /// <returns>List of calendar events</returns>
    public async Task<List<CalendarEvent>> GetEventsAsync(TimeWindow timeWindow, string? userPrincipalName = null)
    {
        // Calculate start and end dates based on time window
        var (startDate, endDate) = GetDateRangeForTimeWindow(timeWindow);

        _logger.LogInformation(
            "Fetching calendar events for time window: {TimeWindow} ({StartDate} to {EndDate})",
            timeWindow, startDate, endDate);

        return await GetEventsAsync(startDate, endDate, userPrincipalName);
    }

    /// <summary>
    /// Retrieves calendar events for a custom date range
    /// </summary>
    /// <param name="startDate">Start date/time</param>
    /// <param name="endDate">End date/time</param>
    /// <param name="userPrincipalName">Optional user email</param>
    /// <returns>List of calendar events</returns>
    public async Task<List<CalendarEvent>> GetEventsAsync(
        DateTime startDate,
        DateTime endDate,
        string? userPrincipalName = null)
    {
        try
        {
            // Get the user email from configuration if not provided
            var userEmail = userPrincipalName ?? _configuration["Calendar:UserPrincipalName"];

            if (string.IsNullOrEmpty(userEmail))
            {
                _logger.LogError("User email not provided and no default configured");
                throw new InvalidOperationException("User email must be provided or configured in Calendar:UserPrincipalName");
            }

            _logger.LogInformation("Retrieving calendar events for user: {UserEmail}", userEmail);

            // Get authenticated Graph client
            GraphServiceClient graphClient;
            try
            {
                graphClient = await _graphClientProvider.GetGraphClientAsync();
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogError(ex, "User not authenticated for calendar access");
                throw new InvalidOperationException("User authentication required to access calendar", ex);
            }

            // Format dates for Graph API query
            // Graph API expects ISO 8601 format with timezone: "yyyy-MM-ddTHH:mm:ss"
            var startDateTime = startDate.ToString("yyyy-MM-ddTHH:mm:ss");
            var endDateTime = endDate.ToString("yyyy-MM-ddTHH:mm:ss");

            _logger.LogDebug("Query parameters - Start: {StartDateTime}, End: {EndDateTime}", startDateTime, endDateTime);

            // Query calendar events using calendarView endpoint
            // calendarView is preferred over /events because:
            // 1. It expands recurring events into individual instances
            // 2. It automatically filters by date range
            // 3. It sorts events by start time
            var events = await graphClient.Users[userEmail]
                .Calendar
                .CalendarView
                .GetAsync(requestConfiguration =>
                {
                    // Set query parameters for date range
                    requestConfiguration.QueryParameters.StartDateTime = startDateTime;
                    requestConfiguration.QueryParameters.EndDateTime = endDateTime;

                    // Select only the properties we need (optimization)
                    requestConfiguration.QueryParameters.Select = new[]
                    {
                        "subject",           // Event title
                        "start",             // Start date/time and timezone
                        "end",               // End date/time and timezone
                        "location",          // Event location
                        "organizer",         // Event organizer
                        "isAllDay",          // All-day event flag
                        "bodyPreview"        // Event description preview
                    };

                    // Order by start time (ascending)
                    requestConfiguration.QueryParameters.Orderby = new[] { "start/dateTime" };

                    // Set top to retrieve maximum events (default is 10)
                    requestConfiguration.QueryParameters.Top = 100;
                });

            // Convert Graph API events to our CalendarEvent model
            var calendarEvents = new List<CalendarEvent>();

            if (events?.Value != null)
            {
                _logger.LogInformation("Retrieved {EventCount} events from Microsoft Graph", events.Value.Count);

                foreach (var evt in events.Value)
                {
                    calendarEvents.Add(ConvertToCalendarEvent(evt));
                }
            }
            else
            {
                _logger.LogWarning("No events returned from Microsoft Graph API");
            }

            return calendarEvents;
        }
        catch (ServiceException ex)
        {
            // Graph API specific errors
            _logger.LogError(ex,
                "Microsoft Graph API error: {Message}",
                ex.Message);
            throw new InvalidOperationException(
                $"Failed to retrieve calendar events from Microsoft Graph: {ex.Message}", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error retrieving calendar events");
            throw;
        }
    }

    /// <summary>
    /// Converts a Microsoft Graph Event to our CalendarEvent model
    /// Handles timezone conversion from Graph API format to local time
    /// </summary>
    /// <param name="graphEvent">Microsoft Graph Event object</param>
    /// <returns>CalendarEvent with local and UTC times</returns>
    private CalendarEvent ConvertToCalendarEvent(Event graphEvent)
    {
        // Parse start and end times
        // Graph API returns DateTimeTimeZone objects with separate dateTime and timeZone properties
        var startDateTime = ParseGraphDateTime(graphEvent.Start);
        var endDateTime = ParseGraphDateTime(graphEvent.End);

        return new CalendarEvent
        {
            Id = graphEvent.Id ?? string.Empty,
            Title = graphEvent.Subject ?? "(No subject)",
            StartTime = startDateTime.ToLocalTime(),
            EndTime = endDateTime.ToLocalTime(),
            StartTimeUtc = startDateTime.ToUniversalTime(),
            EndTimeUtc = endDateTime.ToUniversalTime(),
            Location = graphEvent.Location?.DisplayName,
            Organizer = graphEvent.Organizer?.EmailAddress?.Name,
            IsAllDay = graphEvent.IsAllDay ?? false,
            Body = graphEvent.BodyPreview
        };
    }

    /// <summary>
    /// Parses a Graph API DateTimeTimeZone object into a .NET DateTime
    /// </summary>
    /// <param name="dateTimeTimeZone">Graph API DateTimeTimeZone object</param>
    /// <returns>DateTime in the specified timezone</returns>
    private DateTime ParseGraphDateTime(DateTimeTimeZone? dateTimeTimeZone)
    {
        if (dateTimeTimeZone == null || string.IsNullOrEmpty(dateTimeTimeZone.DateTime))
        {
            return DateTime.MinValue;
        }

        // Parse the ISO 8601 datetime string
        if (DateTime.TryParse(dateTimeTimeZone.DateTime, out var dateTime))
        {
            // If timezone is specified and not UTC, convert appropriately
            // Graph API typically returns times in the calendar's timezone
            if (!string.IsNullOrEmpty(dateTimeTimeZone.TimeZone) &&
                dateTimeTimeZone.TimeZone != "UTC")
            {
                try
                {
                    var timeZone = TimeZoneInfo.FindSystemTimeZoneById(dateTimeTimeZone.TimeZone);
                    return TimeZoneInfo.ConvertTimeToUtc(dateTime, timeZone);
                }
                catch (TimeZoneNotFoundException)
                {
                    _logger.LogWarning("Unknown timezone: {TimeZone}, treating as local time", dateTimeTimeZone.TimeZone);
                    return DateTime.SpecifyKind(dateTime, DateTimeKind.Local);
                }
            }

            // If no timezone or UTC, treat as UTC
            return DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
        }

        _logger.LogWarning("Failed to parse datetime: {DateTime}", dateTimeTimeZone.DateTime);
        return DateTime.MinValue;
    }

    /// <summary>
    /// Calculates start and end dates for a given time window
    /// </summary>
    /// <param name="timeWindow">Time window enum value</param>
    /// <returns>Tuple of (startDate, endDate)</returns>
    private (DateTime startDate, DateTime endDate) GetDateRangeForTimeWindow(TimeWindow timeWindow)
    {
        var now = DateTime.Now;

        return timeWindow switch
        {
            TimeWindow.Today => (
                now.Date,                                    // Today at midnight
                now.Date.AddDays(1).AddTicks(-1)             // Today at 23:59:59.999
            ),
            TimeWindow.Next24Hours => (
                now,                                         // Current time
                now.AddHours(24)                             // 24 hours from now
            ),
            TimeWindow.Next7Days => (
                now.Date,                                    // Today at midnight
                now.Date.AddDays(7).AddTicks(-1)             // 7 days from today at 23:59:59.999
            ),
            TimeWindow.ThisWeek => (
                GetStartOfWeek(now),                         // Monday at midnight
                GetEndOfWeek(now)                            // Sunday at 23:59:59.999
            ),
            _ => (now.Date, now.Date.AddDays(1).AddTicks(-1))
        };
    }

    /// <summary>
    /// Gets the start of the week (Monday at midnight)
    /// </summary>
    private DateTime GetStartOfWeek(DateTime date)
    {
        var diff = (7 + (date.DayOfWeek - DayOfWeek.Monday)) % 7;
        return date.AddDays(-diff).Date;
    }

    /// <summary>
    /// Gets the end of the week (Sunday at 23:59:59.999)
    /// </summary>
    private DateTime GetEndOfWeek(DateTime date)
    {
        return GetStartOfWeek(date).AddDays(7).AddTicks(-1);
    }
}
