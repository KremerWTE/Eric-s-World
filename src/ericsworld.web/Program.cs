using ericsworld.web.Components;
using ericsworld.web.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Register Microsoft Graph authentication and calendar services
// GraphAuthService is registered as singleton for token caching across requests
builder.Services.AddSingleton<GraphAuthService>();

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


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
