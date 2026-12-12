namespace DailyTray.Kitchen;

// Does the work inside the program that asks for it.
public class LocalKitchen(OrderBook orders) : IKitchen
{
    public Task<Menu> GetMenu(int school) =>
        Task.FromResult(MenuBook.ForSchool(school));

    public Task<Order> PlaceOrder(NewOrder order) =>
        Task.FromResult(orders.Add(order, DateTime.Now));
}
