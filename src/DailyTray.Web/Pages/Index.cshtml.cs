using DailyTray.Kitchen;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;

namespace DailyTray.Web.Pages;

public class IndexModel(
    IKitchen kitchen,
    Features features,
    IOptionsSnapshot<SiteSettings> settings) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public int School { get; set; } = 17;

    [BindProperty(SupportsGet = true)]
    public string? Without { get; set; }

    [BindProperty]
    public int Lunches { get; set; }

    [BindProperty]
    public int SesameFree { get; set; }

    public static string[] Allergens { get; } = ["Sesame", "Milk", "Wheat"];

    public Menu Menu { get; private set; } = new("", []);
    public Order? Order { get; private set; }
    public Order[] LastOrders { get; private set; } = [];
    public string? Problem { get; private set; }
    public bool ShowTaste { get; private set; }
    public bool ShowDriver { get; private set; }
    public SiteSettings Settings => settings.Value;

    public DateOnly LunchDay => OrderRules.LunchDay(DateTime.Now);

    // Runs when somebody opens the page.
    public async Task OnGetAsync()
    {
        School = Math.Clamp(School, 1, OrderRules.Schools);
        var menu = await kitchen.GetMenu(School);
        Menu = menu with
        {
            Dishes = menu.Dishes
                .Where(d => !d.Allergens.Contains(Without, StringComparer.OrdinalIgnoreCase))
                .ToArray(),
        };
        ShowTaste = await features.IsOnFor("TasteOfTheWeek", School);
        ShowDriver = await features.IsOnFor("ShowDriver", School);
        LastOrders = await kitchen.LastOrders(School);
    }

    // Runs when somebody presses the Order button.
    public async Task OnPostAsync()
    {
        var order = new NewOrder(School, Lunches, SesameFree);
        Problem = OrderRules.Problem(order);

        if (Problem is null)
        {
            Order = await kitchen.PlaceOrder(order);
        }

        await OnGetAsync();
    }
}
