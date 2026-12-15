namespace DailyTray.Kitchen;

public record NewOrder(int School, int Lunches);

public record Order(string Id, int School, int Lunches, DateOnly Day);

// A place that keeps the orders.
public interface IOrderBook
{
    Task<Order> Add(NewOrder wish, DateTime now);
    Task<Order[]> LastOrders(int school);
}

// Keeps the orders in memory: they are gone when the app stops.
public class MemoryOrderBook : IOrderBook
{
    private readonly List<Order> orders = [];

    public Task<Order> Add(NewOrder wish, DateTime now)
    {
        lock (orders)
        {
            var id = $"TRAY-{1042 + orders.Count}";
            var day = OrderRules.LunchDay(now);
            var order = new Order(id, wish.School, wish.Lunches, day);

            orders.Add(order);
            return Task.FromResult(order);
        }
    }

    public Task<Order[]> LastOrders(int school)
    {
        lock (orders)
        {
            var mine = orders.Where(order => order.School == school);
            return Task.FromResult(mine.TakeLast(3).Reverse().ToArray());
        }
    }
}
