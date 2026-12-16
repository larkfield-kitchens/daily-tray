namespace DailyTray.Kitchen;

// Five drivers bring lunches across all 240 schools.
public static class Drivers
{
    private static readonly string[] Names =
        ["Ana", "Ben", "Chika", "Dario", "Elena"];

    public static string ForSchool(int school)
    {
        if (school < 1 || school > OrderRules.Schools)
        {
            throw new ArgumentOutOfRangeException(nameof(school));
        }

        return Names[(school - 1) / 50];
    }
}
