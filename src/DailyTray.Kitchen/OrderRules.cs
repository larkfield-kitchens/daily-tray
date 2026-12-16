namespace DailyTray.Kitchen;

// The rules an order must follow.
public static class OrderRules
{
    public const int Schools = 240;
    public const int MostLunches = 600;

    // An order before 10:00 is for today. A later one is for the next school day.
    public static DateOnly LunchDay(DateTime now)
    {
        var day = DateOnly.FromDateTime(now);

        if (now.Hour >= 10)
        {
            day = day.AddDays(1);
        }

        while (day.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
        {
            day = day.AddDays(1);
        }

        return day;
    }

    // Says what is wrong with an order, or nothing when it is fine.
    public static string? Problem(NewOrder order)
    {
        if (order.School is < 1 or > Schools)
        {
            return $"Choose a school from 1 to {Schools}.";
        }

        if (order.Lunches is < 1 or > MostLunches)
        {
            return $"Order from 1 to {MostLunches} lunches.";
        }

        if (order.SesameFree < 0 || order.SesameFree > order.Lunches)
        {
            return "Not more lunches without sesame than lunches.";
        }

        return null;
    }
}
