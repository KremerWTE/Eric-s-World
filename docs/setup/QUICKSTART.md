# Eric's World - Quick Start Guide

## What Was Built

A **Blazor Server dashboard application** that displays:
- ⏰ **Real-time clock** (local + UTC time)
- 📅 **Microsoft 365 calendar events** with auto-refresh

**Tech Stack**: .NET 9, Blazor Server, Microsoft Graph API, Tailwind CSS

---

## File Structure

```
Eric's-World/
├── src/ericsworld.web/
│   ├── Components/
│   │   ├── Pages/Home.razor                        ← Main dashboard
│   │   └── Shared/
│   │       ├── ClockDisplay.razor                  ← Real-time clock component
│   │       └── CalendarEventsDisplay.razor         ← Calendar events component
│   ├── Services/
│   │   ├── GraphAuthService.cs                     ← OAuth 2.0 authentication
│   │   └── CalendarService.cs                      ← Calendar API integration
│   ├── Models/CalendarEvent.cs                     ← Event data model
│   ├── appsettings.json                            ← Configuration file
│   └── Program.cs                                  ← Startup & DI
├── ErisWorld.sln                                   ← Solution file
├── README.md                                       ← Full documentation
├── SETUP.md                                        ← Detailed setup guide
└── QUICKSTART.md                                   ← This file
```

---

## Before You Run

### 1. Azure AD Setup (Required)

You **must** register an app in Azure AD to access Microsoft Graph API:

1. Go to [Azure Portal](https://portal.azure.com) → **Azure Active Directory** → **App registrations**
2. Click **New registration**:
   - Name: `EricWorld-CalendarApp`
   - Account types: Single tenant
3. Note these values:
   - **Application (client) ID**
   - **Directory (tenant) ID**
4. Create a **client secret**:
   - Go to **Certificates & secrets** → **New client secret**
   - Copy the secret value immediately (shown only once!)
5. Grant **API permissions**:
   - Go to **API permissions** → **Add permission**
   - Select **Microsoft Graph** → **Application permissions**
   - Add **Calendars.Read**
   - Click **Grant admin consent for [organization]**

📖 **Detailed instructions**: See [SETUP.md](SETUP.md)

### 2. Configure appsettings.json

Edit `src/ericsworld.web/appsettings.json`:

```json
{
  "AzureAd": {
    "TenantId": "your-tenant-id-here",
    "ClientId": "your-client-id-here",
    "ClientSecret": "your-client-secret-here"
  },
  "Calendar": {
    "UserPrincipalName": "your.email@yourdomain.com"
  }
}
```

Replace:
- `your-tenant-id-here` with **Directory (tenant) ID** from Azure
- `your-client-id-here` with **Application (client) ID** from Azure
- `your-client-secret-here` with the **secret value** you copied
- `your.email@yourdomain.com` with the email of the user whose calendar to display

---

## Run Locally

```bash
# Navigate to project folder
cd src/ericsworld.web

# Restore dependencies
dotnet restore

# Run the application
dotnet run
```

**Open browser**: https://localhost:5001

You should see:
- ✅ Real-time clock showing local and UTC time
- ✅ Upcoming calendar events from Microsoft 365
- ✅ Time window selector (Today / Next 24 Hours / Next 7 Days)

---

## Common Errors

### "Configuration error: Azure AD configuration is incomplete"
❌ **Problem**: Missing Azure AD credentials in appsettings.json
✅ **Fix**: Verify TenantId, ClientId, and ClientSecret are filled in

### "Failed to retrieve calendar events"
❌ **Problem**: API permissions not granted or wrong email
✅ **Fix**:
1. Check Azure AD → API permissions → Ensure "Calendars.Read" is granted (green checkmark)
2. Verify Calendar:UserPrincipalName is a valid email in your organization
3. Wait 5-10 minutes for permission changes to propagate

### "No events found" but calendar has events
❌ **Problem**: Wrong user email or time window
✅ **Fix**:
1. Double-check the email in Calendar:UserPrincipalName
2. Try changing time window to "Next 7 Days"
3. Ensure events are in the future

---

## How It Works

### Architecture

```
┌─────────────────────────────────────────────────────┐
│  Blazor Server (Eric's World)                       │
│  ┌─────────────────┐  ┌───────────────────────┐    │
│  │ ClockDisplay    │  │ CalendarEventsDisplay │    │
│  │ Component       │  │ Component             │    │
│  └────────┬────────┘  └───────────┬───────────┘    │
│           │                       │                 │
│           │                       ▼                 │
│           │              ┌──────────────────┐       │
│           │              │ CalendarService  │       │
│           │              └────────┬─────────┘       │
│           │                       │                 │
│           │                       ▼                 │
│           │              ┌──────────────────┐       │
│           └──────────────│ GraphAuthService │       │
│                          └────────┬─────────┘       │
└───────────────────────────────────┼─────────────────┘
                                    │ OAuth 2.0
                                    ▼
                    ┌────────────────────────────┐
                    │  Microsoft Graph API       │
                    │  (Office 365 Calendar)     │
                    └────────────────────────────┘
```

### Component Flow

1. **ClockDisplay.razor** (src/ericsworld.web/Components/Shared/ClockDisplay.razor:47)
   - Uses `System.Threading.Timer` to update every second
   - Displays `DateTime.Now` (local) and `DateTime.UtcNow` (UTC)

2. **CalendarEventsDisplay.razor** (src/ericsworld.web/Components/Shared/CalendarEventsDisplay.razor)
   - Calls `ICalendarService.GetEventsAsync()` to fetch events
   - Auto-refreshes every 5 minutes
   - Displays events with time, location, organizer

3. **CalendarService.cs** (src/ericsworld.web/Services/CalendarService.cs:134)
   - Calls Microsoft Graph API: `GET /users/{email}/calendar/calendarView`
   - Converts Graph API events to `CalendarEvent` model
   - Handles timezone conversion

4. **GraphAuthService.cs** (src/ericsworld.web/Services/GraphAuthService.cs:85)
   - Implements OAuth 2.0 client credentials flow
   - Acquires access token from Azure AD
   - Caches token for reuse

### OAuth 2.0 Flow

```
1. App starts → GraphAuthService requests token from Azure AD
2. Azure AD validates ClientId + ClientSecret + TenantId
3. Azure AD issues access token (valid ~1 hour)
4. GraphServiceClient uses token for all Graph API calls
5. Token auto-refreshes when expired
```

---

## Customization

### Change Refresh Interval

Edit `appsettings.json`:
```json
{
  "Calendar": {
    "RefreshIntervalSeconds": 180  // 3 minutes instead of 5
  }
}
```

### Change Default Time Window

Edit `appsettings.json`:
```json
{
  "Calendar": {
    "DefaultTimeWindow": "Next7Days"  // Options: Today, Next24Hours, Next7Days, ThisWeek
  }
}
```

### Customize UI Colors

Edit `Components/Shared/ClockDisplay.razor` or `CalendarEventsDisplay.razor` and change Tailwind CSS classes:

```razor
<!-- Change clock background from blue to purple -->
<div class="bg-gradient-to-br from-purple-900 to-purple-700">
```

---

## Production Deployment

### Option 1: Azure App Service

```bash
# Publish
dotnet publish -c Release -o ./publish

# Deploy to Azure
az webapp deployment source config-zip \
  --resource-group your-rg \
  --name ericsworld-app \
  --src ./publish.zip
```

**Important**: Set environment variables in Azure Portal:
- Go to App Service → Configuration → Application settings
- Add: `AzureAd__ClientSecret`, `Calendar__UserPrincipalName`, etc.

### Option 2: IIS

1. Publish: `dotnet publish -c Release -o C:\inetpub\ericsworld`
2. Create IIS site pointing to the folder
3. Set app pool to **No Managed Code**
4. Enable **WebSockets**
5. Add environment variables in IIS Configuration Editor

📖 **Full deployment guide**: See [SETUP.md#production-deployment](SETUP.md#production-deployment)

---

## What's Next?

### Extend Functionality
- **Add more Graph API features**: Mail, tasks, teams messages
- **Multi-user support**: Display calendars from multiple users
- **Dark mode**: Add theme switcher
- **Mobile responsive**: Optimize for tablets/phones

### Improve Security
- **Use Azure Key Vault** for secrets instead of appsettings.json
- **Implement Managed Identity** (no passwords!)
- **Add IP restrictions** for production
- **Rotate client secrets** regularly

### Monitoring
- **Add Application Insights** for telemetry
- **Set up health checks** for uptime monitoring
- **Configure alerts** for API failures

---

## Resources

- **Full Documentation**: [README.md](README.md)
- **Detailed Setup**: [SETUP.md](SETUP.md)
- **Microsoft Graph API**: [Calendar Docs](https://learn.microsoft.com/en-us/graph/api/resources/calendar)
- **Blazor Documentation**: [Microsoft Learn](https://learn.microsoft.com/en-us/aspnet/core/blazor/)
- **GitHub Repo**: https://github.com/wtesolutions/Eric-s-World

---

**Built with 💙 using .NET 9 and Microsoft Graph**
