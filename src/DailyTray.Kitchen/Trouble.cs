using System.Diagnostics;

namespace DailyTray.Kitchen;

// Makes the trouble that the practice switches ask for. Normally it does nothing.
public class Trouble(Practice practice)
{
    private readonly List<byte[]> neverGivenBack = [];

    public void BeforeMenu()
    {
        var oneIn = practice.FailOneIn;

        if (oneIn > 0 && Random.Shared.Next(oneIn) == 0)
        {
            throw new InvalidOperationException("Practice: this menu fails on purpose");
        }

        if (practice.LeakMegabytes > 0)
        {
            var block = new byte[practice.LeakMegabytes * 1024 * 1024];
            Array.Fill(block, (byte)1);
            lock (neverGivenBack) { neverGivenBack.Add(block); }
        }

        var watch = Stopwatch.StartNew();
        while (watch.ElapsedMilliseconds < practice.BusyMilliseconds) { }
    }

    public Task BeforeRecipe() => Task.Delay(practice.SlowRecipeMilliseconds);
}
