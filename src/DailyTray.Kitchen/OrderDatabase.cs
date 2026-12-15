using System.Data.Common;
using Microsoft.Data.Sqlite;

namespace DailyTray.Kitchen;

// Opens the database. A file on your computer, or Azure SQL in the cloud:
// the address decides, and the rest of the app does not notice.
public class OrderDatabase(string address)
{
    public async Task<DbConnection> Open()
    {
        DbConnection connection = address.StartsWith("Server=")
            ? AzureSql.Connect(address)
            : new SqliteConnection(address);

        await connection.OpenAsync();
        return connection;
    }
}

public static class CommandExtensions
{
    // A value travels next to the command and is never read as a command.
    public static DbCommand With(this DbCommand command, string name, object value)
    {
        var parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.Value = value;
        command.Parameters.Add(parameter);
        return command;
    }
}
