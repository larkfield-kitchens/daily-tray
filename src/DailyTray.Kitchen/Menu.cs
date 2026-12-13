using Larkfield.Allergens;

namespace DailyTray.Kitchen;

// A dish is a name and its ingredients. The warnings are worked out from them.
public record Dish(string Name, params string[] Ingredients)
{
    public string[] Allergens => AllergenLabels.ForDish(Ingredients);

    public bool Vegetarian => !Ingredients.Any(i => i is "chicken" or "fish");
}

public record Menu(string Name, Dish[] Dishes);
