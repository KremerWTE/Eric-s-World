# Eric's World - Detailed Setup Guide

This guide provides step-by-step instructions for setting up Eric's World Calendar Dashboard, including Azure AD app registration, API permissions, and local development configuration.

## Table of Contents

1. [Prerequisites](#prerequisites)
2. [Azure AD App Registration](#azure-ad-app-registration)
3. [API Permissions Configuration](#api-permissions-configuration)
4. [Application Configuration](#application-configuration)
5. [Local Development Setup](#local-development-setup)
6. [Testing the Application](#testing-the-application)
7. [Production Deployment](#production-deployment)
8. [Troubleshooting](#troubleshooting)

---

## Prerequisites

### Required Software

| Software | Version | Download Link |
|----------|---------|---------------|
| .NET SDK | 9.0 or later | [Download](https://dotnet.microsoft.com/download/dotnet/9.0) |
| Git | Latest | [Download](https://git-scm.com/downloads) |
| Code Editor | Any (VS Code recommended) | [VS Code](https://code.visualstudio.com/) |

### Required Accounts

- **Azure AD Account**: Office 365 or Azure subscription with permissions to register applications
- **Microsoft 365 Calendar**: User account with calendar events

### Verify .NET Installation

```bash
dotnet --version
# Should output: 9.0.x or higher
```

---

## Azure AD App Registration

### Step 1: Access Azure Portal

1. Navigate to [Azure Portal](https://portal.azure.com)
2. Sign in with your organization account
3. Search for **"Azure Active Directory"** or **"Microsoft Entra ID"**
4. Click on the service

### Step 2: Register New Application

1. In the left sidebar, click **"App registrations"**
2. Click **"+ New registration"** button
3. Fill in the registration form:

   **Name**: `EricWorld-CalendarApp` (or your preferred name)

   **Supported account types**: Select based on your needs:
   - **Single tenant**: Only accounts in your organization (recommended for internal apps)
   - **Multi-tenant**: Accounts in any organizational directory

   **Redirect URI**: Leave blank for now (not needed for client credentials flow)

4. Click **"Register"**

### Step 3: Copy Application IDs

After registration, you'll see the app overview page. **Copy and save these values**:

1. **Application (client) ID**
   - Example: `12345678-90ab-cdef-1234-567890abcdef`
   - This is your `ClientId`

2. **Directory (tenant) ID**
   - Example: `abcdef12-3456-7890-abcd-ef1234567890`
   - This is your `TenantId`

**Screenshot location**: Top of the overview page

### Step 4: Create Client Secret

1. In the left sidebar, click **"Certificates & secrets"**
2. Click **"+ New client secret"**
3. Fill in the form:
   - **Description**: `EricWorld Production Secret` (or your preferred name)
   - **Expires**: Choose expiration period
     - Recommended: 24 months for production
     - Note: You'll need to rotate before expiration

4. Click **"Add"**
5. **IMMEDIATELY copy the secret value** (shown only once!)
   - Example: `abc123~XYZ789.def456`
   - This is your `ClientSecret`
   - **Important**: You cannot retrieve this value later. If lost, create a new secret.

### Step 5: Save Your Credentials

Create a temporary secure file (DO NOT commit to Git):

```
TenantId: [paste your tenant ID]
ClientId: [paste your client ID]
ClientSecret: [paste your secret value]
```

---

## API Permissions Configuration

### Step 1: Add API Permissions

1. In your app registration, click **"API permissions"** in the left sidebar
2. Click **"+ Add a permission"**
3. Select **"Microsoft Graph"**
4. Choose **"Application permissions"** (not Delegated)
   - **Why Application permissions?** The app accesses calendars without user sign-in (server-to-server)

### Step 2: Select Calendar Permissions

1. Expand the **"Calendars"** section
2. Check the following permissions:
   - ✅ **Calendars.Read** - Read calendars in all mailboxes

   **Alternative** (if you need write access):
   - ✅ **Calendars.ReadWrite** - Read and write calendars in all mailboxes

3. Click **"Add permissions"**

### Step 3: Grant Admin Consent

**Important**: Application permissions require admin consent.

1. After adding permissions, you'll see a warning: "Not granted for [organization]"
2. Click **"✓ Grant admin consent for [organization]"**
3. Click **"Yes"** to confirm
4. Verify the status changes to "Granted for [organization]" (green checkmark)

**If you don't have admin permissions**:
- Contact your Azure AD administrator
- Provide them with the app name and required permission: `Calendars.Read`

### Step 4: Verify Permissions

Your permissions list should show:

| API / Permission name | Type | Admin consent | Status |
|----------------------|------|---------------|--------|
| Microsoft Graph - Calendars.Read | Application | Required | ✓ Granted |

---

## Application Configuration

### Step 1: Clone the Repository

```bash
git clone https://github.com/wtesolutions/Eric-s-World.git
cd Eric-s-World
```

### Step 2: Configure appsettings.json

1. Open `src/ericsworld.web/appsettings.json`
2. Update the Azure AD section with your values:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "AzureAd": {
    "TenantId": "YOUR_TENANT_ID_HERE",
    "ClientId": "YOUR_CLIENT_ID_HERE",
    "ClientSecret": "YOUR_CLIENT_SECRET_HERE",
    "Instance": "https://login.microsoftonline.com/",
    "CallbackPath": "/signin-oidc"
  },
  "MicrosoftGraph": {
    "BaseUrl": "https://graph.microsoft.com/v1.0",
    "Scopes": [ "https://graph.microsoft.com/.default" ]
  },
  "Calendar": {
    "DefaultTimeWindow": "Today",
    "RefreshIntervalSeconds": 300,
    "UserPrincipalName": "your.email@yourdomain.com"
  }
}
```

3. Replace the following values:
   - `YOUR_TENANT_ID_HERE` → Your Azure AD tenant ID
   - `YOUR_CLIENT_ID_HERE` → Your application (client) ID
   - `YOUR_CLIENT_SECRET_HERE` → Your client secret value
   - `your.email@yourdomain.com` → Email of the user whose calendar to display

### Step 3: Environment Variables (Optional but Recommended)

For better security, use environment variables for secrets:

**Windows (PowerShell)**:
```powershell
$env:AzureAd__TenantId="your-tenant-id"
$env:AzureAd__ClientId="your-client-id"
$env:AzureAd__ClientSecret="your-secret"
$env:Calendar__UserPrincipalName="user@domain.com"
```

**Windows (Command Prompt)**:
```cmd
set AzureAd__TenantId=your-tenant-id
set AzureAd__ClientId=your-client-id
set AzureAd__ClientSecret=your-secret
set Calendar__UserPrincipalName=user@domain.com
```

**Linux/macOS**:
```bash
export AzureAd__TenantId="your-tenant-id"
export AzureAd__ClientId="your-client-id"
export AzureAd__ClientSecret="your-secret"
export Calendar__UserPrincipalName="user@domain.com"
```

**Note**: When using environment variables, you can remove secrets from appsettings.json

---

## Local Development Setup

### Step 1: Restore Dependencies

```bash
cd src/ericsworld.web
dotnet restore
```

### Step 2: Build the Application

```bash
dotnet build
```

**Expected output**:
```
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

### Step 3: Run the Application

```bash
dotnet run
```

**Expected output**:
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:5001
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
```

### Step 4: Access the Application

Open your browser and navigate to:
- **HTTPS**: `https://localhost:5001`
- **HTTP**: `http://localhost:5000` (redirects to HTTPS)

---

## Testing the Application

### Verify Clock Display

You should see:
- ✅ Current local time updating every second
- ✅ Current UTC time updating every second
- ✅ Timezone labels
- ✅ Current date displayed

### Verify Calendar Integration

#### Success Indicators:
- ✅ "Upcoming Events" section loads
- ✅ Events from your calendar are displayed
- ✅ Event details show: title, time, location
- ✅ Time window selector works (Today, Next 24 Hours, etc.)
- ✅ Refresh button works

#### Troubleshooting Failed Calendar Load:

**Error: "Configuration error: Azure AD configuration is incomplete"**
```
Solution:
1. Verify appsettings.json has all three values: TenantId, ClientId, ClientSecret
2. Check for typos in the values
3. Ensure no extra spaces or quotes
```

**Error: "Failed to retrieve calendar events from Microsoft Graph"**
```
Possible causes:
1. API permissions not granted → Go to Azure AD and grant admin consent
2. Client secret expired → Create new secret in Azure AD
3. User email incorrect → Verify Calendar:UserPrincipalName
4. User doesn't exist → Check the email is valid in your organization
```

### Test Different Time Windows

1. Click the time window dropdown
2. Select "Next 7 Days"
3. Verify more events load (if you have upcoming events)
4. Try "Next 24 Hours" and "This Week"

### Test Auto-Refresh

1. Add a new event to your calendar (in another tab/Outlook)
2. Wait 5 minutes (default refresh interval)
3. Or click the "Refresh" button manually
4. Verify the new event appears

---

## Production Deployment

### Environment Variables in Production

**NEVER deploy with secrets in appsettings.json**. Use one of these methods:

#### Option 1: Azure App Service Configuration

1. In Azure Portal, go to your App Service
2. Click **"Configuration"** → **"Application settings"**
3. Add new settings:
   - `AzureAd__TenantId` = your-tenant-id
   - `AzureAd__ClientId` = your-client-id
   - `AzureAd__ClientSecret` = your-secret
   - `Calendar__UserPrincipalName` = user@domain.com

4. Click **"Save"**

#### Option 2: Azure Key Vault (Most Secure)

1. Create Azure Key Vault
2. Add secrets:
   - `AzureAd--TenantId`
   - `AzureAd--ClientId`
   - `AzureAd--ClientSecret`

3. Enable Managed Identity on your App Service
4. Grant App Service access to Key Vault
5. Configure Key Vault references in App Service configuration

#### Option 3: IIS Configuration

1. Open IIS Manager
2. Select your application
3. Click **"Configuration Editor"**
4. Navigate to `system.webServer/aspNetCore`
5. Click **"environmentVariables"** → **"..."**
6. Add environment variables

### Publish the Application

```bash
cd src/ericsworld.web
dotnet publish -c Release -o ./publish
```

### Deploy to IIS

1. Copy `publish` folder to server
2. Create IIS website pointing to the folder
3. Set application pool to **"No Managed Code"**
4. Enable **WebSockets** in IIS features
5. Configure environment variables (see above)

### Deploy to Azure App Service

```bash
# Login to Azure
az login

# Create App Service Plan (if needed)
az appservice plan create --name ericsworld-plan --resource-group your-rg --sku B1

# Create Web App
az webapp create --name ericsworld-app --plan ericsworld-plan --resource-group your-rg

# Deploy
az webapp deployment source config-zip --resource-group your-rg --name ericsworld-app --src ./publish.zip
```

---

## Troubleshooting

### Authentication Issues

**Problem**: "AADSTS700016: Application not found in the directory"
```
Solution:
- Verify TenantId is correct
- Ensure app registration exists in your Azure AD tenant
```

**Problem**: "AADSTS7000215: Invalid client secret provided"
```
Solution:
- Client secret may be expired
- Create new secret in Azure AD → Certificates & secrets
- Update ClientSecret in configuration
```

### API Permission Issues

**Problem**: "Insufficient privileges to complete the operation"
```
Solution:
1. Go to Azure AD → App registrations → Your app
2. Click API permissions
3. Verify "Calendars.Read" is listed with "Application" type
4. Click "Grant admin consent for [organization]"
5. Wait 5-10 minutes for changes to propagate
```

**Problem**: "Access denied" or "403 Forbidden"
```
Solution:
- Ensure admin consent was granted (green checkmark in Azure AD)
- Verify user email in Calendar:UserPrincipalName exists
- Check that user has an Office 365 license with Exchange Online
```

### Calendar Data Issues

**Problem**: "No events found" but calendar has events
```
Solution:
1. Verify UserPrincipalName is correct (check for typos)
2. Check time window selection (Today vs Next 7 Days)
3. Verify events are in the future
4. Check that calendar isn't private/hidden
5. Try a different user's calendar to isolate the issue
```

**Problem**: Wrong timezone displayed
```
Solution:
- Events should show in server's local timezone
- Check server timezone settings
- Graph API returns times in calendar's timezone
```

### Performance Issues

**Problem**: Slow event loading
```
Solution:
1. Reduce RefreshIntervalSeconds (default 300 = 5 minutes)
2. Limit time window to "Today" instead of "Next 7 Days"
3. Check network latency to Graph API
4. Review application logs for API call times
```

### Development Issues

**Problem**: Tailwind CSS styles not working
```
Solution:
1. Check that CDN script is in App.razor: <script src="https://cdn.tailwindcss.com"></script>
2. Clear browser cache (Ctrl+F5 or Cmd+Shift+R)
3. Check browser console for errors
```

**Problem**: Clock not updating
```
Solution:
1. Check browser console for SignalR errors
2. Verify WebSockets are enabled (IIS / App Service)
3. Check firewall isn't blocking WebSocket connections
4. Review Blazor Server render mode in Program.cs
```

---

## Next Steps

After successful setup:

1. **Customize the UI**: Edit components in `Components/Shared/` to match your branding
2. **Add Features**: Extend with additional Microsoft Graph capabilities (mail, tasks, etc.)
3. **Monitor Usage**: Set up Application Insights for monitoring
4. **Security Hardening**: Implement IP restrictions, rotate secrets regularly

---

## Additional Resources

### Microsoft Documentation
- [Microsoft Graph API - Calendar](https://learn.microsoft.com/en-us/graph/api/resources/calendar)
- [Azure AD App Registration](https://learn.microsoft.com/en-us/azure/active-directory/develop/quickstart-register-app)
- [Blazor Server](https://learn.microsoft.com/en-us/aspnet/core/blazor/)

### Code References
- `Services/GraphAuthService.cs:85` - OAuth 2.0 authentication flow
- `Services/CalendarService.cs:134` - Graph API calendar query
- `Components/Shared/ClockDisplay.razor:47` - Real-time clock implementation

---

**Need Help?**
Create an issue on [GitHub](https://github.com/wtesolutions/Eric-s-World/issues) with:
- Error message (full text)
- Steps to reproduce
- Configuration (redact secrets!)
- Application logs
