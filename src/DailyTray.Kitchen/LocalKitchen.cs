namespace DailyTray.Kitchen;

// Does the work inside the program that asks for it.
public class LocalKitchen(OrderBook orders, Practice practice) : IKitchen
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
        Task.FromResult(orders.Add(order, DateTime.Now));

    // The recipes are in the code today, so this takes no time.
    private async Task ReadRecipe(Dish dish)
    {
        await Task.Delay(practice.SlowRecipeMilliseconds);
    }
}
