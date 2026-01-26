# Eric's World - TODO List

## ✅ Completed (Current Session)

### Core Application
- [x] Full-screen weekly calendar view (Mon-Fri, 6am-8pm)
- [x] Real-time clock displays (Eastern Time + UTC)
- [x] Microsoft Graph API integration for Office 365 calendar
- [x] OpenWeatherMap API integration
- [x] NewsAPI integration for US headlines
- [x] Admin configuration page (/admin)
- [x] Automatic data refresh (calendar: 5min, weather: 10min, news: 15min)

### UI/UX Improvements
- [x] Removed grey "About" bar
- [x] Removed left sidebar navigation menu
- [x] Removed time column from calendar grid
- [x] Optimized sizing to fit on single screen (no scrolling)
- [x] 5 equal-width day columns
- [x] Compact 52px per hour slots
- [x] Muted blue event cards (#6B9BD1)
- [x] Teal/slate gradient header and footer
- [x] Responsive layout for 1080p displays

### Configuration
- [x] Updated location to Hillsborough, NC 27278
- [x] Set timezone to Eastern Time (EST/EDT)
- [x] Configured port 5248

### Git & Documentation
- [x] Created Kremer-dev branch
- [x] Initialized git repository
- [x] Committed all files (89 files, 65,290+ lines)
- [x] Pushed to https://github.com/wtesolutions/Eric-s-World.git
- [x] Created comprehensive documentation (README, SETUP, API_SETUP, etc.)

---

## 🔧 Pending Items

### API Keys Setup (User Action Required)
- [ ] Obtain OpenWeatherMap API key
  - Sign up at https://openweathermap.org/
  - Wait 10-15 minutes for activation
  - Add to appsettings.json
- [ ] Obtain NewsAPI key
  - Sign up at https://newsapi.org/
  - Add to appsettings.json
- [ ] Configure Azure AD for Office 365 calendar
  - Follow SETUP.md guide
  - Create Azure AD app registration
  - Add tenant ID, client ID, and client secret to appsettings.json
  - Add user email to Calendar:UserPrincipalName

### Nice-to-Have Enhancements
- [ ] Add event detail modal/popup on click
- [ ] Add color coding for different event types
- [ ] Add day/week navigation controls
- [ ] Add timezone selector
- [ ] Add weather forecast (multi-day)
- [ ] Add news category filter
- [ ] Add keyboard shortcuts documentation
- [ ] Add mobile responsive layout
- [ ] Add dark mode toggle
- [ ] Add settings page for runtime configuration

### Testing & Deployment
- [ ] Test with real Office 365 calendar data
- [ ] Test with API keys configured
- [ ] Performance testing with large event count
- [ ] Cross-browser testing (Chrome, Firefox, Edge, Safari)
- [ ] Deploy to Azure App Service / production environment
- [ ] Set up CI/CD pipeline
- [ ] Configure environment variables for production

### Documentation
- [ ] Add screenshots to README.md
- [ ] Create video walkthrough
- [ ] Document keyboard shortcuts
- [ ] Add troubleshooting section
- [ ] Create developer setup guide

---

## 📝 Known Issues

### Current
- None reported

### To Investigate
- Weather API timeout handling
- Calendar event overlap rendering
- News ticker scroll performance on slower machines

---

## 🎯 Future Ideas

- Multi-calendar support (multiple users/calendars)
- Calendar event CRUD operations (add/edit/delete)
- Integration with other calendar services (Google Calendar, Outlook.com)
- Custom theme/color selection
- Export calendar view as image/PDF
- Email notifications for upcoming events
- Voice control integration
- Multi-monitor support with different views
- Integration with task management systems (Trello, Asana)
- Meeting room booking integration

---

**Last Updated:** 2026-01-26
**Branch:** Kremer-dev
**Status:** Development - Core features complete, API configuration pending
