namespace DailyTray.Kitchen;

// Says when the van is at a school. Nobody wrote a test for this yet.
public static class DeliveryTimes
{
    public static TimeOnly ForSchool(int school, bool snow, bool sportsDay)
    {
        var time = new TimeOnly(11, 0);

        if (school <= 60)
        {
            time = time.AddMinutes(5);
        }
        else if (school <= 120)
        {
            time = time.AddMinutes(15);
        }
        else if (school <= 180)
        {
            time = time.AddMinutes(25);
        }
        else
        {
            time = time.AddMinutes(35);
        }

        if (snow)
        {
            time = time.AddMinutes(20);
        }

        if (sportsDay)
        {
            time = time.AddMinutes(-30);
        }

        return time;
    }

    public static string Text(TimeOnly time)
    {
        if (time < new TimeOnly(11, 0))
        {
            return "Early today";
        }

        if (time > new TimeOnly(11, 45))
        {
            return "Late today";
        }

        return $"At {time:HH:mm}";
    }
}
