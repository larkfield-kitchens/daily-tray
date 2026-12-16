namespace DailyTray.Kitchen;

// Four drivers bring the lunches. Each one has fifty schools.
public static class Drivers
{
    private static readonly string[] Names = ["Ana", "Ben", "Chika", "Dario"];

    public static string ForSchool(int school) => Names[school / 50];
}
