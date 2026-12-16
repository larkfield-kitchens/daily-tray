using System.Data.Common;
using DailyTray.Kitchen;

namespace DailyTray.Database;

// Keeps a list inside the database of the changes it already has.
public class ChangeList(OrderDatabase database)
{
    // Runs every file in "changes" that this database has not seen yet.
    // Stops at the first one that fails, and answers: did everything work?
    public async Task<bool> BringUpToDate(Action<string> say)
    {
        var folder = Path.Combine(AppContext.BaseDirectory, "changes");
        var done = await AlreadyDone();

        foreach (var file in Directory.GetFiles(folder).Order())
        {
            var name = Path.GetFileName(file);

            if (done.Contains(name))
            {
                say($"{name}  was already there");
                continue;
            }

            try
            {
                await Apply(name, File.ReadAllText(file));
                say($"{name}  done");
            }
            catch (DbException problem)
            {
                say($"{name}  failed, and nothing of it stays");
                say(problem.Message);
                return false;
            }
        }

        return true;
    }

    private async Task<HashSet<string>> AlreadyDone()
    {
        await using var connection = await database.Open();
        var command = connection.CreateCommand();
        var names = new HashSet<string>();

        try
        {
            command.CommandText = "SELECT Name FROM Changes";
            await using var rows = await command.ExecuteReaderAsync();

            while (await rows.ReadAsync())
            {
                names.Add(rows.GetString(0));
            }
        }
        catch (DbException)
        {
            // A new database has no list yet, so we start one.
            command.CommandText =
                "CREATE TABLE Changes (Name NVARCHAR(100) NOT NULL PRIMARY KEY)";
            await command.ExecuteNonQueryAsync();
        }

        return names;
    }

    // The change and its line in the list succeed together, or not at all.
    private async Task Apply(string name, string sql)
    {
        await using var connection = await database.Open();
        await using var together = await connection.BeginTransactionAsync();

        var command = connection.CreateCommand();
        command.Transaction = together;
        command.CommandText = sql;
        await command.ExecuteNonQueryAsync();

        command.CommandText = "INSERT INTO Changes (Name) VALUES (@name)";
        command.With("@name", name);
        await command.ExecuteNonQueryAsync();

        await together.CommitAsync();
    }
}
