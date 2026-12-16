using DailyTray.Kitchen;

namespace DailyTray.Api;

// Finds orders by a part of their day, like 2026-12.
public static class OrderSearch
{
    public static async Task<List<string>> Find(string day, OrderDatabase database)
    {
        await using var connection = await database.Open();

        var command = connection.CreateCommand();
        command.CommandText =
            "SELECT Number FROM Orders WHERE Day LIKE @day";
        command.With("@day", day + "%");
        await using var rows = await command.ExecuteReaderAsync();

        var found = new List<string>();

        while (await rows.ReadAsync())
        {
            found.Add($"TRAY-{rows.GetInt32(0)}");
        }

        return found;
    }
}
