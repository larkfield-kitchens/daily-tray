using DailyTray.Kitchen;
using DailyTray.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.FeatureManagement;

var builder = WebApplication.CreateBuilder(args);
builder.AddSettingsFromAzure();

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
    builder.Services.AddHttpClient<IKitchen, KitchenClient>(client =>
        client.BaseAddress = new Uri(api));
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
