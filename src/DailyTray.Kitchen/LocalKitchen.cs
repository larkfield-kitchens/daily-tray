using System.Diagnostics;

namespace DailyTray.Kitchen;

// Does the work inside the program that asks for it.
public class LocalKitchen(IOrderBook orders, Trouble trouble) : IKitchen
{
    public async Task<Menu> GetMenu(int school)
    {
        trouble.BeforeMenu();
        var menu = MenuBook.ForSchool(school);

        foreach (var dish in menu.Dishes)
        {
            await ReadRecipe(dish);
        }

        return menu;
    }

    public Task<Order> PlaceOrder(NewOrder order) =>
        orders.Add(order, DateTime.Now);

    public Task<Order[]> LastOrders(int school) =>
        orders.LastOrders(school);

    // Every recipe is a step of its own when somebody follows the request.
    public static readonly ActivitySource Steps = new("DailyTray.Kitchen");

    // The recipes are in the code today, so this takes no time.
    private async Task ReadRecipe(Dish dish)
    {
        using var step = Steps.StartActivity($"Read the recipe: {dish.Name}");
        await trouble.BeforeRecipe();
    }
}
