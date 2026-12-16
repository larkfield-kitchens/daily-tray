using DailyTray.Kitchen;
using DailyTray.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;
using Microsoft.FeatureManagement;
using Polly;

var builder = WebApplication.CreateBuilder(args);
builder.AddSettingsFromAzure();
builder.Services.AddTelemetry(builder.Configuration, "daily-tray-web");

// Nobody signs in to this site, so its form needs no anti-forgery cookie.
builder.Services.AddRazorPages(options =>
    options.Conventions.ConfigureFilter(new IgnoreAntiforgeryTokenAttribute()));

// With an address, the site asks the API. Without one, it does that work itself.
var api = builder.Configuration["Api:Address"];

if (string.IsNullOrEmpty(api))
{
    builder.Services.AddKitchen(builder.Configuration);
}
else
{
    // When the API does not answer, ask again a few times, a little later each
    // time. Never repeat an order: the school would get its lunches twice.
    builder.Services
        .AddHttpClient<IKitchen, KitchenClient>(client =>
            client.BaseAddress = new Uri(api))
        .AddResilienceHandler("ask again", plan =>
        {
            var again = new HttpRetryStrategyOptions { MaxRetryAttempts = 3 };
            again.Delay = TimeSpan.FromMilliseconds(200);
            again.DisableForUnsafeHttpMethods();
            plan.AddRetry(again);
        });
}

builder.Services.AddFeatureManagement();
builder.Services.AddScoped<Features>();
builder.Services.Configure<SiteSettings>(builder.Configuration.GetSection("Site"));
builder.Services.Configure<SupplierSettings>(
    builder.Configuration.GetSection("Supplier"));

var app = builder.Build();

// Every answer says which version gave it, also when it is an error.
app.Use((context, next) =>
{
    context.Response.OnStarting(() =>
    {
        context.Response.Headers["X-Version"] = AppVersion.Current.Version;
        return Task.CompletedTask;
    });
    return next();
});

app.UseExceptionHandler("/Problem");
app.UseSettingsFromAzure();
app.MapStaticAssets();
app.MapRazorPages();
app.MapGet("/health", () => "Healthy");
app.MapGet("/version", () => AppVersion.Current);

// Shows which settings are in use. A secret shows only its fingerprint.
app.MapGet("/settings", (
    IOptionsSnapshot<SiteSettings> site,
    IOptionsSnapshot<SupplierSettings> supplier) => new
    {
        site.Value.Name,
        site.Value.Notice,
        SupplierKey = supplier.Value.Fingerprint,
    });

app.Lifetime.ApplicationStarted.Register(() =>
{
    Console.WriteLine($"Daily Tray is running: {app.Urls.FirstOrDefault()}");
    Console.WriteLine("Press Ctrl+C to stop it.");
});

app.Run();
