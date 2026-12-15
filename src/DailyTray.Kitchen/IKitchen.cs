namespace DailyTray.Kitchen;

// What a school can ask the kitchen.
public interface IKitchen
{
    Task<Menu> GetMenu(int school);
    Task<Order> PlaceOrder(NewOrder order);
    Task<Order[]> LastOrders(int school);
}
