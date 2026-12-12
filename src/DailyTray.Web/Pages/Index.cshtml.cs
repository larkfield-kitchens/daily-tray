using DailyTray.Kitchen;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DailyTray.Web.Pages;

public class IndexModel(IKitchen kitchen) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public int School { get; set; } = 17;

    [BindProperty]
    public int Lunches { get; set; }

    public Menu Menu { get; private set; } = new("", []);
    public Order? Order { get; private set; }
    public string? Problem { get; private set; }

    public DateOnly LunchDay => OrderRules.LunchDay(DateTime.Now);

    // Runs when somebody opens the page.
    public async Task OnGetAsync()
    {
        School = Math.Clamp(School, 1, OrderRules.Schools);
        Menu = await kitchen.GetMenu(School);
    }

    // Runs when somebody presses the Order button.
    public async Task OnPostAsync()
    {
        var order = new NewOrder(School, Lunches);
        Problem = OrderRules.Problem(order);

        if (Problem is null)
        {
            Order = await kitchen.PlaceOrder(order);
        }

        await OnGetAsync();
    }
}
