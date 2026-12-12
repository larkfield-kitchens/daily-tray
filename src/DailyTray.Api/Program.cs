using DailyTray.Api;
using DailyTray.Kitchen;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.SetMinimumLevel(LogLevel.Warning);
builder.Services.AddSingleton<OrderBook>();
builder.Services.AddSingleton<IKitchen, LocalKitchen>();

var app = builder.Build();
KitchenApi.AddRoutes(app);

app.Lifetime.ApplicationStarted.Register(() =>
    Console.WriteLine($"The API is running: {app.Urls.FirstOrDefault()}"));

app.Run();
