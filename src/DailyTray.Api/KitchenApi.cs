using DailyTray.Kitchen;

namespace DailyTray.Api;

// The addresses other programs can call, and what each one answers.
public class KitchenApi
{
    public static void AddRoutes(WebApplication app)
    {
        app.MapGet("/health", () => "Healthy");
        app.MapGet("/version", () => AppVersion.Current);

        app.MapGet("/menus/{school}", (int school, IKitchen kitchen) =>
            kitchen.GetMenu(school));

        app.MapGet("/orders/{school}", (int school, IKitchen kitchen) =>
            kitchen.LastOrders(school));

        app.MapGet("/search", (string day, IServiceProvider parts) =>
            OrderSearch.Find(day, parts.GetRequiredService<OrderDatabase>()));

        app.MapPost("/orders", async (NewOrder order, IKitchen kitchen) =>
        {
            var problem = OrderRules.Problem(order);

            return problem is null
                ? Results.Ok(await kitchen.PlaceOrder(order))
                : Results.BadRequest(problem);
        });
    }
}
