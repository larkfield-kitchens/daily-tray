using DailyTray.Kitchen;

namespace DailyTray.UnitTests;

public class DishTests
{
    [Fact]
    public void A_soup_without_meat_or_fish_is_vegetarian()
    {
        var soup = new Dish("Tomato soup", "tomato", "carrot", "basil");

        Assert.True(soup.Vegetarian);
    }

    [Fact]
    public void Baked_fish_is_not_vegetarian()
    {
        var fish = new Dish("Baked fish", "fish", "lemon", "potato");

        Assert.False(fish.Vegetarian);
    }
}
