namespace DailyTray.Kitchen;

// Does the work inside the program that asks for it.
public class LocalKitchen(IOrderBook orders, Practice practice) : IKitchen
{
    public async Task<Menu> GetMenu(int school)
    {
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

    // The recipes are in the code today, so this takes no time.
    private async Task ReadRecipe(Dish dish)
    {
        await Task.Delay(practice.SlowRecipeMilliseconds);
    }
}
