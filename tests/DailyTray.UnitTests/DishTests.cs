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

    // Why: protects the school kids with a sesame allergy, who must see the warning on the orange-menu salad.
    [Fact]
    public void A_cucumber_salad_with_sesame_oil_shows_the_sesame_label()
    {
        var salad = MenuBook.ForSchool(2).Dishes.Single(d => d.Name == "Cucumber salad");

        Assert.Contains("Sesame", salad.Allergens);
    }
}
