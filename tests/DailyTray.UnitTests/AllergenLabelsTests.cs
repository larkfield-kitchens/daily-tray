using Larkfield.Allergens;

namespace DailyTray.UnitTests;

public class AllergenLabelsTests
{
    [Fact]
    public void A_dish_with_tahini_shows_the_sesame_label()
    {
        var labels = AllergenLabels.ForDish(["chickpeas", "tahini"]);

        Assert.Contains("Sesame", labels);
    }

    [Fact]
    public void A_dish_with_sesame_seeds_shows_the_sesame_label()
    {
        var labels = AllergenLabels.ForDish(["green beans", "sesame seeds"]);

        Assert.Contains("Sesame", labels);
    }

    [Fact]
    public void Soy_sauce_needs_two_labels()
    {
        var labels = AllergenLabels.ForDish(["soy sauce"]);

        Assert.Equal(["Soy", "Wheat"], labels);
    }

    [Fact]
    public void A_dish_without_allergens_shows_no_label()
    {
        var labels = AllergenLabels.ForDish(["tomato", "carrot"]);

        Assert.Empty(labels);
    }
}
