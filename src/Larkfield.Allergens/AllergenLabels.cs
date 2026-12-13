namespace Larkfield.Allergens;

// Reads the ingredients of a dish and answers: which warnings must it carry?
public static class AllergenLabels
{
    public static string[] ForDish(string[] ingredients)
    {
        var labels = new SortedSet<string>();

        foreach (var ingredient in ingredients)
        {
            labels.UnionWith(ForIngredient(ingredient));
        }

        return labels.ToArray();
    }

    // One ingredient can need more than one warning, like soy sauce.
    private static string[] ForIngredient(string ingredient)
    {
        switch (ingredient)
        {
            case "tahini":
            case "sesame seeds":
            case "sesame oil":
                return ["Sesame"];

            case "milk":
            case "cheese":
            case "yogurt":
                return ["Milk"];

            case "wheat flour":
            case "pasta":
                return ["Wheat"];

            case "soy sauce":
                return ["Soy", "Wheat"];

            case "egg":
                return ["Egg"];

            case "fish":
                return ["Fish"];

            default:
                return [];
        }
    }
}
