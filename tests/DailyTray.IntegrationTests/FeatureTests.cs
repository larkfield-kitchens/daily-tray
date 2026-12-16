using DailyTray.Web;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace DailyTray.IntegrationTests;

public class FeatureTests(WebApplicationFactory<KitchenClient> site)
    : IClassFixture<WebApplicationFactory<KitchenClient>>
{
    private const string Switch =
        "feature_management:feature_flags:0:enabled";
    private const string DriverSwitch =
        "feature_management:feature_flags:1:enabled";

    // Why: the other 235 schools must not see a try-out.
    [Theory]
    [InlineData(true, 17, true)]
    [InlineData(true, 18, false)]
    [InlineData(false, 17, false)]
    public async Task Only_pilot_schools_see_the_taste_of_the_week(
        bool switchedOn, int school, bool visible)
    {
        var client = site
            .WithWebHostBuilder(
                host => host.UseSetting(Switch, $"{switchedOn}"))
            .CreateClient();

        var page = await client.GetStringAsync($"/?school={school}");

        Assert.Equal(visible, page.Contains("Taste of the week"));
    }

    // Why: new driver notice rolls out to pilot schools first.
    [Theory]
    [InlineData(true, 17, true)]
    [InlineData(true, 240, false)]
    [InlineData(false, 17, false)]
    public async Task Only_pilot_schools_see_the_driver_notice(
        bool switchedOn, int school, bool visible)
    {
        var client = site
            .WithWebHostBuilder(
                host => host.UseSetting(DriverSwitch, $"{switchedOn}"))
            .CreateClient();

        var page = await client.GetStringAsync($"/?school={school}");

        Assert.Equal(visible, page.Contains("Your driver is"));
    }
}
