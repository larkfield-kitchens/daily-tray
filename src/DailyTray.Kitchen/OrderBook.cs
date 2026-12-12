namespace DailyTray.Kitchen;

public record NewOrder(int School, int Lunches);

public record Order(string Id, int School, int Lunches, DateOnly Day);

// Keeps the orders in memory: they are gone when the app stops.
public class OrderBook
{
    private readonly List<Order> orders = [];

    public Order Add(NewOrder wish, DateTime now)
    {
        lock (orders)
        {
            var id = $"TRAY-{1042 + orders.Count}";
            var day = OrderRules.LunchDay(now);
            var order = new Order(id, wish.School, wish.Lunches, day);

            orders.Add(order);
            return order;
        }
    }
}
