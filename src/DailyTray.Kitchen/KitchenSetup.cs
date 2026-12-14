using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DailyTray.Kitchen;

// Puts the parts of a kitchen together. The site and the API both use this.
public static class KitchenSetup
{
    public static void AddKitchen(
        this IServiceCollection services, IConfiguration settings)
    {
        var practice = settings.GetSection("Practice").Get<Practice>()
            ?? new Practice();

        services.AddSingleton(practice);
        services.AddSingleton<OrderBook>();
        services.AddSingleton<IKitchen, LocalKitchen>();
    }
}
