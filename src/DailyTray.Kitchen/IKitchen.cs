namespace DailyTray.Kitchen;

// What a school can ask the kitchen: show the menu, and take an order.
public interface IKitchen
{
    Task<Menu> GetMenu(int school);
    Task<Order> PlaceOrder(NewOrder order);
}
