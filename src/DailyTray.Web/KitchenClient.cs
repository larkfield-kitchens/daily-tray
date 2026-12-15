using DailyTray.Kitchen;

namespace DailyTray.Web;

// Asks the API over the network. Used when the API runs at its own address.
public class KitchenClient(HttpClient api) : IKitchen
{
    public async Task<Menu> GetMenu(int school) =>
        (await api.GetFromJsonAsync<Menu>($"menus/{school}"))!;

    public async Task<Order> PlaceOrder(NewOrder order)
    {
        var answer = await api.PostAsJsonAsync("orders", order);
        answer.EnsureSuccessStatusCode();
        return (await answer.Content.ReadFromJsonAsync<Order>())!;
    }

    public async Task<Order[]> LastOrders(int school) =>
        (await api.GetFromJsonAsync<Order[]>($"orders/{school}"))!;
}
