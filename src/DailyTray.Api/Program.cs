using DailyTray.Api;
using DailyTray.Kitchen;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.SetMinimumLevel(LogLevel.Warning);
builder.Services.AddTelemetry(builder.Configuration, "daily-tray-api");
builder.Services.AddKitchen(builder.Configuration);

var app = builder.Build();
KitchenApi.AddRoutes(app);

app.Lifetime.ApplicationStarted.Register(() =>
    Console.WriteLine($"The API is running: {app.Urls.FirstOrDefault()}"));

app.Run();
