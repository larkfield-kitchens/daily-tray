using DailyTray.Web;
using Microsoft.AspNetCore.Hosting;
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

    [Fact]
    public async Task A_dish_with_one_warning_still_shows_it()
    {
        var page = await site.CreateClient().GetStringAsync("/?school=3");

        Assert.Contains("Beans with sesame", page);
        Assert.Contains("Contains sesame", page);
    }

    // Why: protects a child with a sesame allergy, who must not see a dish with sesame.
    [Fact]
    public async Task A_school_that_hides_sesame_does_not_see_the_chicken_noodles()
    {
        var page = await site.CreateClient()
            .GetStringAsync("/?school=17&without=Sesame");

        Assert.DoesNotContain("Chicken noodles", page);
        Assert.Contains("Cucumber salad", page);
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

    // Why: everybody can open this page, also a stranger.
    [Fact]
    public async Task The_settings_page_never_shows_the_supplier_key()
    {
        var withKey = site.WithWebHostBuilder(host =>
            host.UseSetting("Supplier:ApiKey", "only-a-test-value"));

        var answer = await withKey.CreateClient().GetStringAsync("/settings");

        Assert.Contains("supplierKey", answer);
        Assert.DoesNotContain("only-a-test-value", answer);
    }
}
