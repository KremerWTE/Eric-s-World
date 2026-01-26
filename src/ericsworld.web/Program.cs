using ericsworld.web.Components;
using ericsworld.web.Services;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.Identity.Web;
using Microsoft.Identity.Web.UI;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Add HTTP context accessor for authentication
builder.Services.AddHttpContextAccessor();

// Configure authentication based on mode
var authMode = builder.Configuration["Authentication:Mode"];

if (authMode == "UserDelegated")
{
    builder.Services.AddAuthentication(OpenIdConnectDefaults.AuthenticationScheme)
        .AddMicrosoftIdentityWebApp(builder.Configuration.GetSection("AzureAd"))
        .EnableTokenAcquisitionToCallDownstreamApi()
        .AddMicrosoftGraph(builder.Configuration.GetSection("MicrosoftGraph"))
        .AddInMemoryTokenCaches();

    builder.Services.AddControllersWithViews()
        .AddMicrosoftIdentityUI();
}

builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();

// Register Microsoft Graph authentication and calendar services
// GraphAuthService is registered as singleton for token caching across requests
builder.Services.AddSingleton<GraphAuthService>();

// Register hybrid auth services
builder.Services.AddSingleton<IAuthenticationModeProvider, AuthenticationModeProvider>();
builder.Services.AddScoped<IGraphClientProvider, HybridGraphClientProvider>();

// CalendarService is registered as scoped (per-request lifetime)
builder.Services.AddScoped<ICalendarService, CalendarService>();

// Register Weather and News services
builder.Services.AddHttpClient(); // Required for API calls
builder.Services.AddScoped<IWeatherService, OpenWeatherMapService>();
builder.Services.AddScoped<INewsService, NewsApiService>();

// Add logging
builder.Services.AddLogging();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

// Add authentication middleware
app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Map controller endpoints for Microsoft Identity UI
app.MapControllers();

app.Run();
