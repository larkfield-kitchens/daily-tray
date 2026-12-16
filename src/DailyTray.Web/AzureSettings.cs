using System.Diagnostics.CodeAnalysis;
using Azure.Extensions.AspNetCore.Configuration.Secrets;
using Azure.Identity;

namespace DailyTray.Web;

// Reads settings from Azure, when we have an address.
// On your own computer there is no address, and the app uses its own file.
// It needs a real Azure, so the tests of the pipeline do not count it.
[ExcludeFromCodeCoverage]
public static class AzureSettings
{
    private static readonly DefaultAzureCredential Identity = new();

    public static void AddSettingsFromAzure(this WebApplicationBuilder builder)
    {
        var vault = builder.Configuration["Vault:Address"];
        var store = builder.Configuration["AppConfiguration:Address"];

        if (!string.IsNullOrEmpty(vault))
        {
            // Looks again every minute, so a new key needs no restart.
            var plan = new AzureKeyVaultConfigurationOptions
            {
                ReloadInterval = TimeSpan.FromMinutes(1),
            };

            builder.Configuration.AddAzureKeyVault(new Uri(vault), Identity, plan);
        }

        if (!string.IsNullOrEmpty(store))
        {
            builder.Configuration.AddAzureAppConfiguration(options => options
                .Connect(new Uri(store), Identity)
                .UseFeatureFlags(flags => flags
                    .SetRefreshInterval(TimeSpan.FromSeconds(30)))
                .ConfigureKeyVault(keys => keys.SetCredential(Identity))
                .ConfigureRefresh(refresh => refresh
                    .RegisterAll()
                    .SetRefreshInterval(TimeSpan.FromSeconds(30))));

            builder.Services.AddAzureAppConfiguration();
        }
    }

    // Looks for changed settings while people use the site.
    public static void UseSettingsFromAzure(this WebApplication app)
    {
        if (!string.IsNullOrEmpty(app.Configuration["AppConfiguration:Address"]))
        {
            app.UseAzureAppConfiguration();
        }
    }
}
