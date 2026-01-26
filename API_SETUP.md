# API Setup Guide - Weather & News

This guide explains how to obtain and configure API keys for the weather and news services in Eric's World.

---

## Overview

Eric's World uses two external APIs:

1. **OpenWeatherMap** - Current weather data
2. **NewsAPI.org** - News headlines

Both services offer **free tiers** with generous limits for personal/development use.

---

## 1. OpenWeatherMap API Setup

### Step 1: Create Account

1. Go to [OpenWeatherMap](https://openweathermap.org/)
2. Click **Sign In** → **Create an Account**
3. Fill in your details:
   - Email address
   - Username
   - Password
4. Verify your email address

### Step 2: Generate API Key

1. After logging in, go to [API Keys](https://home.openweathermap.org/api_keys)
2. You'll see a default API key already created
3. **Copy the API key** (it looks like: `YOUR_OPENWEATHERMAP_API_KEY`)
4. Or create a new key:
   - Enter a name (e.g., "Eric's World")
   - Click **Generate**
   - Copy the new key

### Step 3: Verify API Key

**Important**: New API keys take **10-15 minutes** to activate!

Test your key with this URL (replace `YOUR_API_KEY`):
```
https://api.openweathermap.org/data/2.5/weather?q=New York,NY,US&appid=YOUR_API_KEY&units=imperial
```

You should see JSON weather data for New York.

### Step 4: Configure in Eric's World

Edit `src/ericsworld.web/appsettings.json`:

```json
{
  "Weather": {
    "OpenWeatherMapApiKey": "YOUR_OPENWEATHERMAP_API_KEY",
    "City": "New York",
    "StateCode": "NY",
    "CountryCode": "US"
  }
}
```

**Location Options**:
- **City**: Your city name (e.g., "Los Angeles", "Chicago", "Miami")
- **StateCode**: US state code (e.g., "CA", "IL", "FL") - Optional
- **CountryCode**: ISO 3166 country code (e.g., "US", "GB", "CA") - Optional

**Examples**:
```json
// Los Angeles, California
"City": "Los Angeles",
"StateCode": "CA",
"CountryCode": "US"

// London, UK
"City": "London",
"StateCode": "",
"CountryCode": "GB"

// Toronto, Canada
"City": "Toronto",
"StateCode": "ON",
"CountryCode": "CA"
```

### Free Tier Limits

| Feature | Limit |
|---------|-------|
| API Calls | 1,000 calls/day |
| Rate Limit | 60 calls/minute |
| Update Frequency | Every 10 minutes |
| Cost | **FREE** |

**Note**: The weather widget auto-refreshes every 10 minutes to stay within limits.

---

## 2. NewsAPI.org Setup

### Step 1: Create Account

1. Go to [NewsAPI.org](https://newsapi.org/)
2. Click **Get API Key**
3. Fill in the registration form:
   - First name
   - Email address
   - Password
   - Select "Individual" (for personal use)
4. Verify your email address

### Step 2: Get API Key

1. After logging in, you'll see your API key on the dashboard
2. **Copy the API key** (it looks like: `a1b2c3d4e5f6789012345678901234`)
3. The key is active immediately (no waiting period)

### Step 3: Verify API Key

Test your key with this URL (replace `YOUR_API_KEY`):
```
https://newsapi.org/v2/top-headlines?country=us&apiKey=YOUR_API_KEY
```

You should see JSON news data with headlines.

### Step 4: Configure in Eric's World

Edit `src/ericsworld.web/appsettings.json`:

```json
{
  "News": {
    "NewsApiKey": "a1b2c3d4e5f6789012345678901234",
    "Country": "us",
    "DefaultCategory": ""
  }
}
```

**Configuration Options**:

**Country Codes** (ISO 3166):
- `us` - United States
- `gb` - United Kingdom
- `ca` - Canada
- `au` - Australia
- See [full list](https://newsapi.org/docs/endpoints/top-headlines)

**Categories** (optional):
- Leave empty (`""`) for all categories
- `business` - Business news
- `technology` - Tech news
- `sports` - Sports news
- `entertainment` - Entertainment
- `health` - Health news
- `science` - Science news

**Examples**:
```json
// US Business News
"Country": "us",
"DefaultCategory": "business"

// UK Technology News
"Country": "gb",
"DefaultCategory": "technology"

// Canada All Categories
"Country": "ca",
"DefaultCategory": ""
```

### Free Tier Limits

| Feature | Limit |
|---------|-------|
| API Calls | 100 calls/day |
| Rate Limit | - |
| Data Age | Up to 1 month |
| Commercial Use | **Not allowed** |
| Cost | **FREE** |

**Note**: The news ticker auto-refreshes every 15 minutes to stay within limits.

### ⚠️ Free Tier Restrictions

The free tier has a **100 calls/day** limit. If you exceed this:
- The app will display mock/placeholder news
- No errors will be shown to users
- Check logs for "NewsAPI error" messages

**For production/commercial use**, upgrade to a paid plan at [NewsAPI Pricing](https://newsapi.org/pricing).

---

## 3. Alternative: Mock Data (No API Keys)

If you don't want to use API keys (testing, development, or exceeded limits), Eric's World will automatically fall back to **mock data**.

### Mock Weather
- Temperature: 72°F
- Condition: Partly Cloudy
- Location: New York, NY

### Mock News
- 8 generic headlines
- Includes categories: Business, Tech, Sports, Weather, Science, Politics, Entertainment, Health

**To use mock data**:
- Simply leave the API keys as `"YOUR_API_KEY"` or remove them
- The application will detect invalid/missing keys and use fallback data

---

## 4. Environment Variables (Production)

For production deployments, **never commit API keys** to source control.

### Option 1: Environment Variables

**Windows (PowerShell)**:
```powershell
$env:Weather__OpenWeatherMapApiKey="your-key-here"
$env:News__NewsApiKey="your-key-here"
```

**Linux/macOS**:
```bash
export Weather__OpenWeatherMapApiKey="your-key-here"
export News__NewsApiKey="your-key-here"
```

**Docker**:
```yaml
environment:
  - Weather__OpenWeatherMapApiKey=your-key-here
  - News__NewsApiKey=your-key-here
```

### Option 2: Azure App Service

1. Go to Azure Portal → Your App Service
2. Click **Configuration** → **Application settings**
3. Add new settings:
   - `Weather__OpenWeatherMapApiKey` = `your-key`
   - `News__NewsApiKey` = `your-key`
4. Click **Save**

### Option 3: User Secrets (Development)

**Visual Studio / VS Code**:
```bash
cd src/ericsworld.web
dotnet user-secrets set "Weather:OpenWeatherMapApiKey" "your-key-here"
dotnet user-secrets set "News:NewsApiKey" "your-key-here"
```

---

## 5. Testing Your Configuration

### Test Weather

1. Run the application:
   ```bash
   cd src/ericsworld.web
   dotnet run
   ```

2. Open browser: `https://localhost:5001`

3. Look at the footer (bottom-left):
   - ✅ **Success**: Shows emoji, temperature, condition, location
   - ⚠️ **Loading**: Shows "Loading..." (wait 5-10 seconds)
   - ❌ **Error**: Shows "Unavailable" → Check API key

### Test News

1. Look at the footer (bottom-center):
   - ✅ **Success**: Headlines scroll across screen
   - ⚠️ **Loading**: Shows "Loading news headlines..."
   - ❌ **Error**: Shows "News service unavailable" → Check API key

### Check Logs

View application logs for detailed error messages:

**Console Output**:
```
info: ericsworld.web.Services.OpenWeatherMapService[0]
      Weather fetched successfully: 72°F, Clear in New York, US

info: ericsworld.web.Services.NewsApiService[0]
      Fetched 8 news articles
```

**Error Messages**:
```
error: ericsworld.web.Services.OpenWeatherMapService[0]
      OpenWeatherMap API error: 401 - Invalid API key

error: ericsworld.web.Services.NewsApiService[0]
      NewsAPI error: 401 - Your API key is invalid or incorrect
```

---

## 6. Troubleshooting

### Weather Issues

**Problem**: "Unavailable" shown in weather widget

**Solutions**:
1. ✅ Verify API key is correct (check for copy/paste errors)
2. ✅ Wait 10-15 minutes for new API keys to activate
3. ✅ Check city name spelling
4. ✅ Test API key with browser URL (see Step 3 above)
5. ✅ Check application logs for error messages

**Problem**: Wrong location shown

**Solutions**:
1. ✅ Update `City`, `StateCode`, `CountryCode` in appsettings.json
2. ✅ Use city name from [OpenWeatherMap City List](https://openweathermap.org/find)
3. ✅ Add state code to disambiguate (e.g., "Portland, OR" vs "Portland, ME")

### News Issues

**Problem**: "News service unavailable" shown

**Solutions**:
1. ✅ Verify API key is correct
2. ✅ Check you haven't exceeded 100 calls/day limit
3. ✅ Verify country code is valid (see [supported countries](https://newsapi.org/docs/endpoints/top-headlines))
4. ✅ Test API key with browser URL (see Step 3 above)

**Problem**: Old news or duplicate headlines

**Solutions**:
1. ✅ Wait 15 minutes for auto-refresh
2. ✅ Restart the application to force refresh
3. ✅ Check NewsAPI.org for current headlines in your country

### Rate Limit Issues

**Problem**: Exceeded API call limits

**Weather** (1,000/day):
- Unlikely to hit (refreshes every 10 min = ~144 calls/day)
- If exceeded: Mock data will be shown

**News** (100/day):
- More likely (refreshes every 15 min = ~96 calls/day)
- If exceeded: Mock data will be shown
- Consider reducing refresh frequency or upgrading plan

---

## 7. API Reference

### OpenWeatherMap

**Documentation**: https://openweathermap.org/api
**Pricing**: https://openweathermap.org/price
**Support**: https://openweathermap.org/faq

### NewsAPI

**Documentation**: https://newsapi.org/docs
**Pricing**: https://newsapi.org/pricing
**Support**: https://newsapi.org/faq

---

## 8. Summary

### Quick Setup Checklist

- [ ] Create OpenWeatherMap account
- [ ] Get OpenWeatherMap API key
- [ ] Wait 10-15 minutes for key activation
- [ ] Create NewsAPI account
- [ ] Get NewsAPI API key
- [ ] Update `appsettings.json` with both keys
- [ ] Configure your city/location
- [ ] Test the application
- [ ] Verify weather widget shows data
- [ ] Verify news ticker scrolls headlines

### Configuration File

Your final `appsettings.json` should look like:

```json
{
  "Weather": {
    "OpenWeatherMapApiKey": "your-actual-openweather-key",
    "City": "New York",
    "StateCode": "NY",
    "CountryCode": "US"
  },
  "News": {
    "NewsApiKey": "your-actual-newsapi-key",
    "Country": "us",
    "DefaultCategory": ""
  }
}
```

---

**Need Help?**

Create an issue on [GitHub](https://github.com/wtesolutions/Eric-s-World/issues) with:
- Error messages from logs
- API test results (browser URL tests)
- Configuration (redact API keys!)
- Screenshots of the issue
