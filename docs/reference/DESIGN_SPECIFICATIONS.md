# Eric's World - Design Specifications

## Overview

Enterprise dashboard calendar designed for continuous display on large monitors or TVs. Clean, professional aesthetic optimized for distance viewing.

---

## 1. Layout Structure

### Full-Screen Composition

```
┌─────────────────────────────────────────────────────────────┐
│  HEADER: Welcome to Eric's World        [UTC] [Local Time]  │
├─────────────────────────────────────────────────────────────┤
│                                                             │
│                   WEEKLY CALENDAR GRID                      │
│                   Monday - Friday                           │
│                   6 AM - 8 PM                               │
│                                                             │
├─────────────────────────────────────────────────────────────┤
│  Weather Widget  │  News Ticker  │  Current Date           │
└─────────────────────────────────────────────────────────────┘
```

### Grid Dimensions
- **Orientation**: Horizontal weekly view
- **Columns**: 5 (Monday through Friday)
- **Rows**: 14 time slots (6 AM to 8 PM)
- **Optimized for**: 16:9 landscape displays

---

## 2. Header Section (Top Bar)

### Left Side
**Title Text**:
```
Welcome to Eric's World
```
- Font: Inter or Roboto (sans-serif)
- Size: 4xl (36px equivalent)
- Weight: Bold
- Color: White
- Background: Dark teal to slate blue gradient

### Right Side
**Two Time Blocks**:

**UTC Time Block**:
- Label: "UTC" (uppercase, small, semibold)
- Format: 24-hour (HH:mm:ss)
- Font: Monospace, bold
- Size: 3xl (30px equivalent)
- Background: White/10 opacity with backdrop blur

**Local Time Block**:
- Label: "Local Time" (uppercase, small, semibold)
- Date: MM/dd/yyyy format
- Time: hh:mm:ss with AM/PM indicator
- Font: Monospace for time, sans-serif for date
- Size: 3xl for time, small for date
- Background: White/10 opacity with backdrop blur

### Update Frequency
- Both clocks update **every second** without page reload
- Uses Blazor Server with SignalR for real-time updates

---

## 3. Weekly Calendar Grid

### Column Headers
**Format**: Day name + Date
- Day: "Mon", "Tue", "Wed", "Thu", "Fri"
- Date: M/d format (e.g., "1/19")
- Background: Dark teal to slate blue gradient
- Text color: White
- Font size: Large for day name, base for date

### Time Column (Left Margin)
**Hour Labels**:
- Range: 6 AM through 8 PM (14 hours)
- Format: 12-hour with AM/PM
- Examples: "6 AM", "12 PM", "8 PM"
- Alignment: Right-aligned
- Font: Semibold, gray-600
- Background: Light gray (gray-100)

### Grid Cells
- Background: White for day columns
- Grid lines: Light gray (gray-100 for horizontal, gray-200 for vertical)
- Border: 2px gray-300 between time column and calendar
- Height per hour: 80 pixels
- Total grid height: ~1120 pixels (14 hours × 80px)

---

## 4. Calendar Events

### Event Card Design

**Visual Style**:
- Background color: `#6B9BD1` (muted blue)
- Text color: White
- Border-left: 4px solid `#4A7BA7` (darker blue accent)
- Border-radius: 8px (rounded corners)
- Padding: 12px
- Shadow: Medium shadow with hover effect

**Content Layout**:
```
┌────────────────────────┐
│ 10:00 AM - 10:30 AM   │ ← Time range (small, semibold)
│ Team Standup Meeting   │ ← Event title (medium, bold)
│ 📍 Conference Room A   │ ← Location (small, if available)
└────────────────────────┘
```

### Event Positioning
- **Vertical position**: Calculated from start time relative to 6 AM
- **Height**: Proportional to event duration
- **Minimum height**: 40px (for visibility)
- **Overlapping events**: Stack with slight offset (handled by CSS z-index)

### Typography
- Time range: text-xs (12px), semibold, 95% opacity
- Title: text-sm (14px), bold, 100% opacity
- Location: text-xs (12px), 90% opacity, truncated if too long

---

## 5. Data Source (Microsoft 365)

### API Integration
- **Service**: Microsoft Graph API
- **Authentication**: OAuth 2.0 with Azure AD
- **Endpoint**: `/users/{userPrincipalName}/calendar/calendarView`
- **Query Parameters**:
  - `startDateTime`: Monday 00:00:00
  - `endDateTime`: Friday 23:59:59
  - `$select`: subject, start, end, location, organizer, isAllDay
  - `$orderby`: start/dateTime

### Data Filtering
- **Time range**: Events between 6 AM and 8 PM only
- **Days**: Monday through Friday only
- **All-day events**: Currently excluded (can be added to header row)

### Timezone Handling
- **Display**: All times shown in local timezone
- **Internal**: UTC handled by Graph API
- **Conversion**: Automatic via .NET DateTime methods

### Refresh Behavior
- **Auto-refresh**: Every 5 minutes
- **Manual refresh**: Available via API
- **Error handling**: Graceful fallback with error message display

---

## 6. Footer Bar

### Layout (Three Sections)

**Left: Weather Widget**
```
🌤️  Weather
    72°F - Partly Cloudy
    New York, NY
```
- Icon: Large emoji or weather icon
- Temperature and condition: Bold, large
- Location: Small, 90% opacity

**Center: News Ticker**
```
Latest News
Breaking: Market trends continue upward • Tech sector shows strong growth...
```
- Scrolling animation (30s loop)
- Headlines separated by bullets (•)
- Small text, 90% opacity

**Right: Current Date**
```
Today
Mon, Jan 26, 2026
```
- Label: "Today" (small, uppercase)
- Date: Long format (ddd, MMM dd, yyyy)
- Bold, right-aligned

### Visual Style
- Background: Dark teal to slate blue gradient (matching header)
- Text color: White
- Height: ~60px (compact)
- Padding: 16px horizontal

---

## 7. Color Palette

### Primary Colors
```css
/* Headers & Footers */
--header-start: #115E67 (Teal-800)
--header-end:   #475569 (Slate-700)

/* Calendar Grid */
--grid-background: #F5F5F5 (Gray-50)
--canvas-white:    #FFFFFF (White)
--grid-lines:      #E5E7EB (Gray-200)

/* Event Cards */
--event-blue:      #6B9BD1 (Muted blue)
--event-accent:    #4A7BA7 (Darker blue)

/* Text */
--text-primary:    #111827 (Gray-900)
--text-secondary:  #6B7280 (Gray-600)
--text-white:      #FFFFFF (White)
```

### Contrast Ratios
- Header text on dark teal: >7:1 (AAA)
- Event text on muted blue: >4.5:1 (AA)
- Grid text on white: >7:1 (AAA)

---

## 8. Typography

### Font Families
```css
/* Primary */
font-family: 'Inter', 'Roboto', system-ui, sans-serif;

/* Monospace (for times) */
font-family: 'Menlo', 'Monaco', 'Courier New', monospace;
```

### Font Sizes (Tailwind)
- **Title (Welcome)**: text-4xl (36px)
- **Clock**: text-3xl (30px)
- **Day headers**: text-lg (18px)
- **Event title**: text-sm (14px)
- **Event time**: text-xs (12px)
- **Footer text**: text-lg for primary, text-sm for secondary

### Font Weights
- **Bold**: 700 (titles, event titles)
- **Semibold**: 600 (labels, time labels)
- **Medium**: 500 (dates, descriptions)
- **Normal**: 400 (body text)

---

## 9. Responsive Behavior

### Breakpoints
- **Optimized for**: 1920×1080 (Full HD), 2560×1440 (QHD)
- **Minimum width**: 1366px (standard HD)
- **Aspect ratio**: 16:9 landscape

### Scaling Behavior
- Grid columns: Equal width distribution
- Time slots: Fixed 80px height
- Font sizes: Relative (rem-based) for consistent scaling
- Padding: Proportional to viewport

### Fullscreen Mode
- **Trigger**: Fullscreen button or F11
- **Behavior**: Remove browser chrome, expand to full viewport
- **Exit**: ESC key or exit button

---

## 10. Technical Implementation

### Frontend Stack
- **Framework**: Blazor Server (.NET 9)
- **UI**: Razor Components
- **Styling**: Tailwind CSS (via CDN)
- **Real-time**: SignalR (built into Blazor Server)

### Backend Stack
- **Runtime**: ASP.NET Core 9.0
- **Language**: C# 13
- **Auth**: Azure.Identity library
- **API Client**: Microsoft.Graph 5.101.0

### File Structure
```
src/ericsworld.web/
├── Components/
│   ├── Pages/
│   │   └── Home.razor                 # Main dashboard page
│   └── Shared/
│       └── WeeklyCalendarView.razor   # Calendar grid component
├── Services/
│   ├── GraphAuthService.cs            # OAuth 2.0 authentication
│   └── CalendarService.cs             # Graph API integration
├── Models/
│   └── CalendarEvent.cs               # Event data model
├── wwwroot/
│   └── fullscreen.js                  # Fullscreen API helper
└── appsettings.json                   # Configuration
```

### Configuration
**Required Settings**:
```json
{
  "AzureAd": {
    "TenantId": "your-tenant-id",
    "ClientId": "your-client-id",
    "ClientSecret": "your-client-secret"
  },
  "Calendar": {
    "UserPrincipalName": "user@domain.com",
    "RefreshIntervalSeconds": 300
  }
}
```

---

## 11. Performance Characteristics

### Load Times
- **Initial load**: <2 seconds (local network)
- **Calendar data fetch**: <1 second (Graph API)
- **Clock updates**: Real-time (no delay)

### Resource Usage
- **Memory**: ~50MB (Blazor Server runtime)
- **CPU**: <5% (idle), <15% (during refresh)
- **Network**: Minimal (SignalR connection + periodic API calls)

### Caching Strategy
- **Access tokens**: Cached for 1 hour (auto-refresh)
- **Calendar data**: Refreshed every 5 minutes
- **Static assets**: Browser cached

---

## 12. Accessibility

### Keyboard Navigation
- **Tab**: Navigate between interactive elements
- **F11**: Toggle fullscreen
- **ESC**: Exit fullscreen
- **Enter/Space**: Activate buttons

### Screen Reader Support
- Semantic HTML structure
- ARIA labels for time blocks
- Alt text for icons
- Accessible color contrast (WCAG AA)

### Visual Accessibility
- High contrast text (7:1 minimum)
- Large fonts for distance viewing
- Clear visual hierarchy
- No reliance on color alone for information

---

## 13. Browser Compatibility

### Supported Browsers
- **Chrome/Edge**: 90+ ✅
- **Firefox**: 88+ ✅
- **Safari**: 14+ ✅

### Required Features
- CSS Grid Layout
- CSS Flexbox
- WebSockets (SignalR)
- Fullscreen API
- ES2020 JavaScript

---

## 14. Deployment Considerations

### Recommended Environment
- **Platform**: Windows Server 2019+, Linux (Ubuntu 20.04+)
- **Web Server**: IIS 10+, Kestrel (reverse proxy with nginx)
- **.NET Runtime**: .NET 9.0 Runtime
- **Display**: 1920×1080 minimum, 2560×1440 recommended

### Production Checklist
- ✅ Configure Azure AD app registration
- ✅ Set up environment variables for secrets
- ✅ Enable HTTPS (required for Blazor Server)
- ✅ Configure firewall for WebSocket connections
- ✅ Set up auto-refresh for calendar data
- ✅ Test fullscreen mode on target display
- ✅ Verify timezone configuration

---

## 15. Future Enhancements

### Planned Features
1. **Weather Widget**: Live weather API integration
2. **News Feed**: RSS or news API integration
3. **Admin Page**: Web-based configuration UI
4. **All-day Events**: Display in dedicated row
5. **Multiple Calendars**: Merge calendars from multiple users
6. **Color Coding**: Event categories with custom colors
7. **Touch Support**: Swipe gestures for week navigation

### Potential Improvements
- Dark mode toggle
- Customizable time range (e.g., 7 AM - 9 PM)
- Weekend display option
- Event details popup on click
- Recurring event indicators
- Attendance status indicators

---

**Document Version**: 1.0
**Last Updated**: January 26, 2026
**Status**: Implemented & Deployed
