using DailyTray.Web;
using Microsoft.AspNetCore.Mvc.Testing;

namespace DailyTray.IntegrationTests;

// Starts the whole site in memory and asks it for pages, like a browser does.
public class SiteTests(WebApplicationFactory<KitchenClient> site)
    : IClassFixture<WebApplicationFactory<KitchenClient>>
{
    [Fact]
    public async Task The_menu_page_shows_the_sesame_warning()
    {
        var page = await site.CreateClient().GetStringAsync("/?school=1");

        Assert.Contains("Falafel wrap", page);
        Assert.Contains("Contains sesame", page);
    }

    // Why: a school that picks a warning on the filter must not see the dishes with it.
    [Fact]
    public async Task The_menu_filter_hides_the_dish_with_the_chosen_warning()
    {
        var page = await site.CreateClient().GetStringAsync("/?school=1&without=Sesame");

        Assert.DoesNotContain("Falafel wrap", page);
        Assert.Contains("Tomato soup", page);
    }

    [Fact]
    public async Task A_school_can_order_lunches()
    {
        var order = new Dictionary<string, string>
        {
            ["school"] = "17",
            ["lunches"] = "25",
        };

        var answer = await site.CreateClient()
            .PostAsync("/", new FormUrlEncodedContent(order));
        var page = await answer.Content.ReadAsStringAsync();

        Assert.Contains("TRAY-1042", page);
    }

    [Fact]
    public async Task The_health_page_answers()
    {
        var answer = await site.CreateClient().GetStringAsync("/health");

        Assert.Equal("Healthy", answer);
    }
}
