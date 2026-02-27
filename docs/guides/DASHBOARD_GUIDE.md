# Eric's World Dashboard - Location Guide

This guide shows you exactly where everything is located on the dashboard.

---

## Dashboard Layout

```
┌────────────────────────────────────────────────────────────────────┐
│  HEADER (Top Bar)                                                  │
│  ┌─────────────────────┐              ┌──────────────────────┐    │
│  │ Welcome to          │              │ UTC     Local Time   │    │
│  │ Eric's World        │              │ [Time]  [Date/Time]  │ ⚙️ │
│  └─────────────────────┘              └──────────────────────┘    │
├────────────────────────────────────────────────────────────────────┤
│                                                                    │
│                     WEEKLY CALENDAR                                │
│   ┌──────┬────────┬────────┬────────┬────────┬────────┐          │
│   │ Time │  Mon   │  Tue   │  Wed   │  Thu   │  Fri   │          │
│   ├──────┼────────┼────────┼────────┼────────┼────────┤          │
│   │ 6 AM │        │        │        │        │        │          │
│   │ 7 AM │        │ [Event]│        │        │        │          │
│   │ ...  │        │        │        │        │        │          │
│   │ 8 PM │        │        │        │        │        │          │
│   └──────┴────────┴────────┴────────┴────────┴────────┘          │
│                                                                    │
├────────────────────────────────────────────────────────────────────┤
│  FOOTER (Bottom Bar)                                               │
│  🌤️ Weather    │  📰 News Headlines Scroll... │  📅 Today's Date  │
└────────────────────────────────────────────────────────────────────┘
```

---

## 1. Current Date & Time Locations

### ⏰ Header (Top Right)

**Location**: Top right of the screen in the header bar

**What's Displayed**:

```
┌─────────────────────────────┐
│ UTC                         │
│ 17:34:56                    │  ← 24-hour format with seconds
└─────────────────────────────┘

┌─────────────────────────────┐
│ Local Time                  │
│ 01/26/2026                  │  ← Date (MM/DD/YYYY)
│ 12:34:56 PM                 │  ← Time with AM/PM
└─────────────────────────────┘
```

**Features**:
- ✅ Updates **every second** automatically
- ✅ UTC time in **24-hour format** (HH:mm:ss)
- ✅ Local time in **12-hour format** (hh:mm:ss AM/PM)
- ✅ Date shown above local time
- ✅ Large, bold, monospace font for easy reading
- ✅ White text on semi-transparent background
- ✅ Always visible (never hidden)

### 📅 Footer (Bottom Right)

**Location**: Bottom right of the screen in the footer bar

**What's Displayed**:

```
┌─────────────────────────────┐
│ Today                       │
│ Sun, Jan 26, 2026          │  ← Long date format
└─────────────────────────────┘
```

**Format**: `ddd, MMM dd, yyyy` (e.g., "Sun, Jan 26, 2026")

---

## 2. Admin Page Location

### 🔗 How to Access Admin Page

**Method 1: Click the ⚙️ Icon**
- Location: Top right corner of the header
- Next to the fullscreen button (⛶)
- Looks like a gear/settings icon: ⚙️

**Method 2: Direct URL**
- Navigate to: `https://localhost:5001/admin`
- Or: `https://your-domain.com/admin`

**Method 3: Keyboard**
- Just type `/admin` in the browser address bar after the domain

### 📝 What's on the Admin Page

The admin page shows:

1. **Office 365 Calendar Configuration**
   - Azure AD Tenant ID
   - Azure AD Client ID
   - Client Secret (hidden)
   - Calendar User Email
   - Instructions for Azure AD setup

2. **Weather Configuration**
   - OpenWeatherMap API Key (hidden)
   - City, State, Country settings
   - Link to get free API key

3. **News Configuration**
   - NewsAPI Key (hidden)
   - Country and category settings
   - Link to get free API key

4. **Configuration File Location**
   - Shows path to `appsettings.json`
   - Quick edit commands
   - Restart instructions

5. **Documentation Links**
   - README
   - Setup Guide
   - API Setup Guide

### ⚠️ Important Notes

**Read-Only Interface**:
- The admin page is **read-only** for security
- It shows your current settings but doesn't allow editing through the browser
- To change settings, edit `appsettings.json` directly

**Why Read-Only?**
- Prevents accidental changes
- Avoids security risks (no web-based password storage)
- Follows best practices for sensitive configuration

---

## 3. Step-by-Step: Configure Calendar

### Quick Setup Process

1. **Open Admin Page**
   - Click ⚙️ icon in top right
   - Or navigate to `/admin`

2. **Note What's Missing**
   - Look at "Office 365 Calendar Configuration" section
   - If you see `YOUR_TENANT_ID`, `YOUR_CLIENT_ID`, etc. → Not configured yet

3. **Edit Configuration File**
   ```bash
   # Open the configuration file
   notepad src\ericsworld.web\appsettings.json
   ```

4. **Update Calendar Settings**
   ```json
   {
     "AzureAd": {
       "TenantId": "paste-your-tenant-id-here",
       "ClientId": "paste-your-client-id-here",
       "ClientSecret": "paste-your-secret-here"
     },
     "Calendar": {
       "UserPrincipalName": "your.email@company.com"
     }
   }
   ```

5. **Get Azure AD Credentials**
   - See the yellow box on the admin page
   - Follow link to [SETUP.md](SETUP.md)
   - Complete Azure AD app registration steps

6. **Restart Application**
   ```bash
   # Stop (Ctrl+C)
   # Start again
   dotnet run
   ```

7. **Verify It Works**
   - Refresh dashboard
   - Calendar should now show your events
   - If errors, check admin page for diagnostics

---

## 4. Visual Reference

### Header Close-Up

```
┌──────────────────────────────────────────────────────────────┐
│ HEADER (Dark Teal/Slate Blue Gradient)                      │
│                                                              │
│  Welcome to Eric's World          [UTC]      [Local Time]   │
│                                   17:34:56   01/26/2026      │
│                                              12:34:56 PM  ⛶ ⚙️│
└──────────────────────────────────────────────────────────────┘
                                                             ↑  ↑
                                                   Fullscreen Admin
```

### Footer Close-Up

```
┌──────────────────────────────────────────────────────────────┐
│ FOOTER (Dark Teal/Slate Blue Gradient)                      │
│                                                              │
│  🌤️ 72°F - Sunny  │  Breaking: News scrolls here...  │  Today│
│  New York, NY     │  Tech news • Sports • More...    │  Sun, │
│                   │                                  │  Jan  │
│                   │                                  │  26,  │
│                   │                                  │  2026 │
└──────────────────────────────────────────────────────────────┘
```

---

## 5. Common Questions

### Q: I don't see the time in the header!

**Check**:
- ✅ Is the application running? (Open `https://localhost:5001`)
- ✅ Is your browser window wide enough? (Minimum 1366px)
- ✅ Try hard refresh: `Ctrl + F5` (Windows) or `Cmd + Shift + R` (Mac)
- ✅ Check browser console for errors (F12)

### Q: The admin page link doesn't work!

**Solutions**:
- ✅ Make sure application is running
- ✅ Try direct URL: `https://localhost:5001/admin`
- ✅ Check for JavaScript errors (F12 console)
- ✅ Verify the file `Components/Pages/Admin.razor` exists

### Q: How do I know if calendar is configured?

**Check Admin Page**:
1. Go to `/admin`
2. Look at "Office 365 Calendar Configuration"
3. If you see:
   - `YOUR_TENANT_ID` → Not configured
   - `12345678-1234-...` → Configured (ID format)
4. Check "Calendar User Email"
   - `YOUR_USER_EMAIL@...` → Not configured
   - `john.doe@company.com` → Configured

**Check Dashboard**:
- If configured: Events show in calendar grid
- If not configured: Calendar is empty (no error shown)
- If error: Red error message in calendar area

### Q: Time is wrong / wrong timezone!

**Timezone Info**:
- **Local Time**: Uses server's local timezone
- **UTC**: Always shows Coordinated Universal Time (GMT+0)

**To Change Local Time**:
- Set your server's timezone (Windows: Settings → Time & Language)
- Or run in different timezone (not recommended)

**Note**: Calendar events are automatically converted to local time from UTC

---

## 6. Keyboard Shortcuts

| Key | Action |
|-----|--------|
| `F11` | Toggle fullscreen (browser native) |
| Click ⛶ | Toggle fullscreen (application) |
| Click ⚙️ | Open admin page |
| `ESC` | Exit fullscreen |
| `Ctrl + F5` | Hard refresh (clear cache) |

---

## 7. Screenshot Reference

### What You Should See

**Normal View** (when properly configured):

```
┌────────────────────────────────────────────────────────┐
│ Welcome to Eric's World    [UTC 17:34:56] [Local Time] │ ← Header with times
├────────────────────────────────────────────────────────┤
│        │ Mon 1/27 │ Tue 1/28 │ Wed 1/29 │ Thu │ Fri  │
├────────┼──────────┼──────────┼──────────┼─────┼──────┤
│ 6 AM   │          │          │          │     │      │
│ 7 AM   │          │          │          │     │      │
│ 8 AM   │ ┌──────┐ │          │          │     │      │ ← Event card
│        │ │Meeting│ │          │          │     │      │   (muted blue)
│ 9 AM   │ └──────┘ │          │          │     │      │
│ ...    │          │          │          │     │      │
├────────────────────────────────────────────────────────┤
│ 🌤️ 72°F │ NEWS: Headlines... │ Sun, Jan 26, 2026    │ ← Footer with date
└────────────────────────────────────────────────────────┘
```

---

## 8. File Locations

For direct editing:

| What | File Path |
|------|-----------|
| **Configuration** | `src/ericsworld.web/appsettings.json` |
| **Dashboard** | `src/ericsworld.web/Components/Pages/Home.razor` |
| **Admin Page** | `src/ericsworld.web/Components/Pages/Admin.razor` |
| **Calendar Grid** | `src/ericsworld.web/Components/Shared/WeeklyCalendarView.razor` |
| **Weather Widget** | `src/ericsworld.web/Components/Shared/WeatherWidget.razor` |
| **News Ticker** | `src/ericsworld.web/Components/Shared/NewsTicker.razor` |

---

**Questions?** See [README.md](README.md) or [SETUP.md](SETUP.md) for detailed documentation.
