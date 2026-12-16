namespace DailyTray.Kitchen;

// Switches that make the app sick on purpose, so that we can practise.
// All of them are off until somebody sets them, for example with
// Practice__SlowRecipeMilliseconds=400
public class Practice
{
    // Every dish waits this long for its recipe.
    public int SlowRecipeMilliseconds { get; set; }

    // One of this many menus fails. 10 means: one in ten. 0 means: none.
    public int FailOneIn { get; set; }

    // Every menu keeps this much memory and never gives it back.
    public int LeakMegabytes { get; set; }

    // Every menu keeps the processor busy for this long.
    public int BusyMilliseconds { get; set; }
}
