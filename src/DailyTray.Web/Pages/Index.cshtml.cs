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

    [BindProperty(SupportsGet = true)]
    public string? Without { get; set; }

    public Menu Menu { get; private set; } = new("", []);
    public string[] Allergens { get; private set; } = [];
    public Order? Order { get; private set; }
    public string? Problem { get; private set; }

    public DateOnly LunchDay => OrderRules.LunchDay(DateTime.Now);

    // Runs when somebody opens the page.
    public async Task OnGetAsync()
    {
        School = Math.Clamp(School, 1, OrderRules.Schools);
        var full = await kitchen.GetMenu(School);
        Allergens = full.Dishes.SelectMany(d => d.Allergens).Distinct().Order().ToArray();
        Menu = string.IsNullOrEmpty(Without) ? full : full.Without(Without);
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
