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

        services.AddSingleton(new Trouble(practice));

        // With an address the orders go to a database. Without one, to memory.
        var address = settings["Database:Address"];

        if (string.IsNullOrEmpty(address))
        {
            services.AddSingleton<IOrderBook, MemoryOrderBook>();
        }
        else
        {
            services.AddSingleton(new OrderDatabase(address));
            services.AddSingleton<IOrderBook, DatabaseOrderBook>();
        }

        services.AddSingleton<IKitchen, LocalKitchen>();
    }
}
