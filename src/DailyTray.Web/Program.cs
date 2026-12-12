using DailyTray.Kitchen;
using DailyTray.Web;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Nobody signs in to this site, so its form needs no anti-forgery cookie.
builder.Services.AddRazorPages(options =>
    options.Conventions.ConfigureFilter(new IgnoreAntiforgeryTokenAttribute()));

// With an address, the site asks the API. Without one, it does that work itself.
var api = builder.Configuration["Api:Address"];

if (string.IsNullOrEmpty(api))
{
    builder.Services.AddSingleton<OrderBook>();
    builder.Services.AddSingleton<IKitchen, LocalKitchen>();
}
else
{
    builder.Services.AddHttpClient<IKitchen, KitchenClient>(client =>
        client.BaseAddress = new Uri(api));
}

var app = builder.Build();

app.MapStaticAssets();
app.MapRazorPages();
app.MapGet("/health", () => "Healthy");
app.MapGet("/version", () => AppVersion.Current);

app.Lifetime.ApplicationStarted.Register(() =>
{
    Console.WriteLine($"Daily Tray is running: {app.Urls.FirstOrDefault()}");
    Console.WriteLine("Press Ctrl+C to stop it.");
});

app.Run();
