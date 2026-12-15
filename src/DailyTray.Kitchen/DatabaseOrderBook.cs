using System.Data.Common;

namespace DailyTray.Kitchen;

// Keeps the orders in a database, so they are still there after a restart.
public class DatabaseOrderBook(OrderDatabase database) : IOrderBook
{
    private const string Insert = """
        INSERT INTO Orders (Number, School, Lunches, Day)
        VALUES (@number, @school, @lunches, @day)
        """;

    private const string Last = """
        SELECT Number, School, Lunches, Day
        FROM Orders WHERE School = @school ORDER BY Number DESC
        """;

    public async Task<Order> Add(NewOrder wish, DateTime now)
    {
        var day = OrderRules.LunchDay(now);

        for (var attempt = 1; ; attempt++)
        {
            try
            {
                return await Save(wish, day);
            }
            catch (DbException) when (attempt < 5)
            {
                // Two orders took the same number. The database refuses the
                // second one. Wait a moment, then try the next number.
                await Task.Delay(Random.Shared.Next(20, 100));
            }
        }
    }

    private async Task<Order> Save(NewOrder wish, DateOnly day)
    {
        await using var connection = await database.Open();

        var command = connection.CreateCommand();
        command.CommandText = "SELECT COALESCE(MAX(Number), 1041) + 1 FROM Orders";
        var number = Convert.ToInt32(await command.ExecuteScalarAsync());

        command.CommandText = Insert;
        command.With("@number", number)
            .With("@school", wish.School)
            .With("@lunches", wish.Lunches)
            .With("@day", day.ToString("yyyy-MM-dd"));
        await command.ExecuteNonQueryAsync();

        return new Order($"TRAY-{number}", wish.School, wish.Lunches, day);
    }

    public async Task<Order[]> LastOrders(int school)
    {
        await using var connection = await database.Open();

        var command = connection.CreateCommand();
        command.CommandText = Last;
        command.With("@school", school);
        await using var rows = await command.ExecuteReaderAsync();

        var orders = new List<Order>();

        while (orders.Count < 3 && await rows.ReadAsync())
        {
            orders.Add(new Order(
                $"TRAY-{rows.GetInt32(0)}",
                rows.GetInt32(1),
                rows.GetInt32(2),
                DateOnly.Parse(rows.GetString(3))));
        }

        return orders.ToArray();
    }
}
