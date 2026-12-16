using System.Diagnostics.CodeAnalysis;
using Azure.Monitor.OpenTelemetry.AspNetCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenTelemetry.Instrumentation.AspNetCore;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace DailyTray.Kitchen;

// Lets a program report on itself: every request, every error, every step.
// It needs a real Azure, so the tests of the pipeline do not count it.
[ExcludeFromCodeCoverage]
public static class Telemetry
{
    public static void AddTelemetry(
        this IServiceCollection services, IConfiguration settings, string part)
    {
        // Azure gives this address to the site. On your computer there is none.
        var address = settings["APPLICATIONINSIGHTS_CONNECTION_STRING"];
        if (string.IsNullOrEmpty(address)) return;

        services.AddOpenTelemetry()
            .WithTracing(steps => steps.AddSource(LocalKitchen.Steps.Name))
            .UseAzureMonitor(options =>
            {
                // Keep every request, so that a count is a real count.
                options.TracesPerSecond = null;
                options.SamplingRatio = 1;
            })
            // This must come last, or Azure writes the name of the site here.
            .ConfigureResource(about =>
                about.AddService(part, serviceVersion: AppVersion.Current.Version));

        // Azure itself asks for these two pages. Those requests are not visitors.
        string[] checks = ["/health", "/robots933456.txt"];
        services.Configure<AspNetCoreTraceInstrumentationOptions>(options =>
            options.Filter = context => !checks.Contains(context.Request.Path.Value));
    }
}
