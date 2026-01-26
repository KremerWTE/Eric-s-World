# Eric's World - Calendar & Time Dashboard

A lightweight Blazor Server web application that displays real-time local and UTC time alongside upcoming events from a Microsoft 365 calendar. Built with .NET 9, Microsoft Graph API, and Tailwind CSS, optimized for dashboard/wall-display viewing.

![Dashboard Preview](docs/dashboard-preview.png)

## Features

### ⏰ Real-Time Clock Display
- **Local Time**: Displays current local date and time with timezone information
- **UTC Time**: Shows coordinated universal time for reference
- **Auto-Update**: Updates every second for real-time accuracy
- **Clear Typography**: Large, readable fonts optimized for wall displays

### 📅 Calendar Integration
- **Office 365 Integration**: Connects to Microsoft 365 calendar via Graph API
- **OAuth 2.0 Authentication**: Secure authentication using Azure AD
- **Flexible Time Windows**:
  - Today's events
  - Next 24 hours
  - Next 7 days
  - This week
- **Rich Event Details**:
  - Event title and time (local and optionally UTC)
  - Location information
  - Organizer details
  - Time until event countdown
- **Auto-Refresh**: Periodically updates events (every 5 minutes)
- **Error Handling**: Graceful fallback when API is unavailable

## Technology Stack

### Backend
- **.NET 9.0** - Latest .NET framework
- **Blazor Server** - Server-side web framework with real-time UI updates
- **C# 13** - Modern C# with nullable reference types

### Frontend
- **Blazor Components** - Component-based UI architecture
- **Tailwind CSS** - Utility-first CSS framework for responsive design
- **SignalR** - Real-time communication (built into Blazor Server)

### APIs & Services
- **Microsoft Graph API 5.101.0** - Office 365 calendar access
- **Azure.Identity 1.17.1** - OAuth 2.0 authentication
- **Microsoft.Identity.Client 4.81.0** - Azure AD client library

## Project Structure

```
Eric's-World/
├── src/
│   └── ericsworld.web/              # Blazor Server application
│       ├── Components/
│       │   ├── Pages/               # Routable pages
│       │   │   └── Home.razor       # Main dashboard page
│       │   ├── Shared/              # Reusable components
│       │   │   ├── ClockDisplay.razor          # Real-time clock
│       │   │   └── CalendarEventsDisplay.razor # Calendar events
│       │   └── Layout/              # Layout components
│       ├── Services/                # Business logic services
│       │   ├── IGraphAuthService.cs           # Auth interface
│       │   ├── GraphAuthService.cs            # Graph authentication
│       │   ├── ICalendarService.cs            # Calendar interface
│       │   └── CalendarService.cs             # Calendar operations
│       ├── Models/                  # Data models
│       │   └── CalendarEvent.cs               # Event model
│       ├── wwwroot/                 # Static files
│       ├── appsettings.json         # Configuration
│       └── Program.cs               # Application startup
├── ErisWorld.sln                    # Solution file
├── README.md                        # This file
└── SETUP.md                         # Detailed setup guide
```

## Quick Start

### Prerequisites
- **.NET 9 SDK** - [Download](https://dotnet.microsoft.com/download/dotnet/9.0)
- **Azure AD Account** - Office 365 or Azure subscription
- **Microsoft 365 Calendar** - With calendar events to display

### 1. Clone the Repository

```bash
git clone https://github.com/wtesolutions/Eric-s-World.git
cd Eric-s-World
```

### 2. Azure AD App Registration

See [SETUP.md](SETUP.md) for detailed instructions on:
- Creating an Azure AD app registration
- Configuring API permissions (Calendars.Read)
- Generating client secret

### 3. Configure Application

Edit `src/ericsworld.web/appsettings.json`:

```json
{
  "AzureAd": {
    "TenantId": "your-tenant-id",
    "ClientId": "your-client-id",
    "ClientSecret": "your-client-secret"
  },
  "Calendar": {
    "UserPrincipalName": "user@yourdomain.com"
  }
}
```

**Important**: Never commit secrets to source control. Use environment variables in production:

```bash
# Windows
set AzureAd__ClientSecret=your-secret-here

# Linux/Mac
export AzureAd__ClientSecret=your-secret-here
```

### 4. Run the Application

```bash
cd src/ericsworld.web
dotnet restore
dotnet run
```

Navigate to: `https://localhost:5001`

## Configuration Reference

### Azure AD Settings

| Setting | Description | Example |
|---------|-------------|---------|
| `TenantId` | Azure AD tenant ID | `12345678-1234-1234-1234-123456789012` |
| `ClientId` | Application (client) ID | `87654321-4321-4321-4321-210987654321` |
| `ClientSecret` | Client secret value | `abc123~def456.ghi789` |

### Calendar Settings

| Setting | Description | Default |
|---------|-------------|---------|
| `UserPrincipalName` | User email for calendar access | `user@domain.com` |
| `DefaultTimeWindow` | Initial time window | `Today` |
| `RefreshIntervalSeconds` | Auto-refresh interval | `300` (5 minutes) |

## Deployment

### IIS Deployment

1. Publish the application:
   ```bash
   dotnet publish -c Release -o ./publish
   ```

2. Configure environment variables in IIS for secrets

3. Set application pool to "No Managed Code"

4. Ensure WebSocket support is enabled

### Azure App Service

1. Configure environment variables in App Service settings:
   - `AzureAd__TenantId`
   - `AzureAd__ClientId`
   - `AzureAd__ClientSecret`
   - `Calendar__UserPrincipalName`

2. Enable Web Sockets in Configuration > General settings

3. Deploy using Visual Studio, VS Code, or GitHub Actions

## Troubleshooting

### Common Issues

**"Configuration error: Azure AD configuration is incomplete"**
- Verify all Azure AD settings in appsettings.json
- Check that client secret hasn't expired

**"Failed to retrieve calendar events"**
- Ensure API permissions are granted and admin consented
- Verify user email in Calendar:UserPrincipalName exists
- Check that the app has Calendars.Read permission

**Clock not updating**
- Check browser console for SignalR connection errors
- Verify application is running in Server render mode

**Tailwind CSS styles not applying**
- Clear browser cache
- Check that CDN script is loading (view page source)

### Logging

Application logs are written to console by default. To enable file logging:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "ericsworld.web": "Debug"
    }
  }
}
```

## API Reference

### Microsoft Graph API Calls

**Calendar Events Query**:
```
GET /users/{userPrincipalName}/calendar/calendarView
  ?startDateTime={start}
  &endDateTime={end}
  &$select=subject,start,end,location,organizer,isAllDay,bodyPreview
  &$orderby=start/dateTime
```

**Required Permissions**:
- `Calendars.Read` - Read user calendars

## Development

### Running in Development Mode

```bash
cd src/ericsworld.web
dotnet watch run
```

Hot reload is enabled - changes to .razor and .cs files trigger automatic rebuild.

### Adding Features

1. Create new components in `Components/Shared/`
2. Add services in `Services/` with interface-first design
3. Register services in `Program.cs`
4. Follow BHI patterns for consistency

### Code Style
- Use nullable reference types
- Follow C# naming conventions (PascalCase for public members)
- Add XML documentation comments to public APIs
- Use async/await for all I/O operations

## Security Considerations

- **Never commit secrets** to source control
- Use **environment variables** or **Azure Key Vault** for production secrets
- Client secret should be **rotated regularly** (Azure AD allows 2 active secrets)
- Use **Managed Identity** when running in Azure for passwordless auth
- **HTTPS only** in production (enforced by ASP.NET Core)

## License

[Specify your license here]

## Credits

- Built with [Blazor Server](https://dotnet.microsoft.com/apps/aspnet/web-apps/blazor)
- Styled with [Tailwind CSS](https://tailwindcss.com/)
- Calendar integration via [Microsoft Graph API](https://learn.microsoft.com/en-us/graph/)
- Inspired by the BHI project architecture

## Support

For issues, questions, or contributions:
- **Issues**: [GitHub Issues](https://github.com/wtesolutions/Eric-s-World/issues)
- **Documentation**: [SETUP.md](SETUP.md)

---

**Eric's World** | Built with ❤️ using .NET and Microsoft Graph
