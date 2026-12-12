using System.Net;
using System.Net.Http.Json;
using DailyTray.Api;
using DailyTray.Kitchen;
using Microsoft.AspNetCore.Mvc.Testing;

namespace DailyTray.IntegrationTests;

public class ApiTests(WebApplicationFactory<KitchenApi> api)
    : IClassFixture<WebApplicationFactory<KitchenApi>>
{
    [Fact]
    public async Task The_api_sends_the_menu_of_a_school()
    {
        var menu = await api.CreateClient().GetFromJsonAsync<Menu>("/menus/2");

        Assert.Equal("Orange menu", menu!.Name);
        Assert.Contains("Sesame", menu.Dishes[0].Allergens);
    }

    [Fact]
    public async Task The_api_refuses_an_order_without_lunches()
    {
        var answer = await api.CreateClient()
            .PostAsJsonAsync("/orders", new NewOrder(School: 17, Lunches: 0));

        Assert.Equal(HttpStatusCode.BadRequest, answer.StatusCode);
    }
}
