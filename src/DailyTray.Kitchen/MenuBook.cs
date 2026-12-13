namespace DailyTray.Kitchen;

// Larkfield Kitchens cooks three menus a day. Every school gets one of them.
public static class MenuBook
{
    private static readonly Menu Green = new("Green menu",
    [
        new Dish("Falafel wrap", "chickpeas", "wheat flour", "tahini"),
        new Dish("Tomato soup", "tomato", "carrot", "basil"),
        new Dish("Yogurt with berries", "yogurt", "berries"),
    ]);

    private static readonly Menu Orange = new("Orange menu",
    [
        new Dish("Chicken noodles", "chicken", "pasta", "soy sauce", "sesame seeds"),
        new Dish("Cucumber salad", "cucumber", "dill", "sesame oil"),
        new Dish("Pear slices", "pear"),
    ]);

    private static readonly Menu Blue = new("Blue menu",
    [
        new Dish("Baked fish", "fish", "lemon", "potato"),
        new Dish("Beans with sesame", "green beans", "sesame seeds"),
        new Dish("Rice pudding", "rice", "milk"),
    ]);

    // School 1 gets Green, school 2 Orange, school 3 Blue, school 4 Green again.
    public static Menu ForSchool(int school) => (school % 3) switch
    {
        1 => Green,
        2 => Orange,
        _ => Blue,
    };
}
