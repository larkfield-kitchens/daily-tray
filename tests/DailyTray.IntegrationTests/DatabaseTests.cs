using DailyTray.Database;
using DailyTray.Kitchen;

namespace DailyTray.IntegrationTests;

// Uses a real database in a file, and deletes the file afterwards.
public class DatabaseTests : IDisposable
{
    private readonly string file = Path.GetRandomFileName() + ".db";

    private OrderDatabase Database => new($"Data Source={file};Pooling=False");

    // Why: a lost order means children without lunch.
    [Fact]
    public async Task An_order_is_still_there_after_a_restart()
    {
        await new ChangeList(Database).BringUpToDate(_ => { });
        var beforeRestart = new DatabaseOrderBook(Database);
        await beforeRestart.Add(new NewOrder(17, 25, SesameFree: 3), DateTime.Now);

        var afterRestart = new DatabaseOrderBook(Database);
        var orders = await afterRestart.LastOrders(school: 17);

        Assert.Equal("TRAY-1042", orders[0].Id);
        Assert.Equal(25, orders[0].Lunches);
        Assert.Equal(3, orders[0].SesameFree);
    }

    // Why: a release that runs again must not damage the orders.
    [Fact]
    public async Task Bringing_a_database_up_to_date_twice_changes_nothing()
    {
        var said = new List<string>();

        await new ChangeList(Database).BringUpToDate(_ => { });
        await new ChangeList(Database).BringUpToDate(said.Add);

        Assert.All(said, line => Assert.EndsWith("was already there", line));
    }

    public void Dispose() => File.Delete(file);
}
