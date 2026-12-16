using System.Diagnostics.CodeAnalysis;
using DailyTray.Kitchen;

namespace DailyTray.Database;

// Lets one program read and write the orders in Azure SQL, and nothing more.
// It needs a real Azure, so the tests of the pipeline do not count it.
[ExcludeFromCodeCoverage]
public class Visitor(OrderDatabase database)
{
    public async Task Allow(string name, Guid clientId)
    {
        // These commands cannot take values from outside, so we check the name.
        if (!name.All(letter => char.IsAsciiLetterOrDigit(letter) || letter == '-'))
        {
            throw new ArgumentException("A name has only letters, digits and dashes.");
        }

        var number = Convert.ToHexString(clientId.ToByteArray());

        await using var connection = await database.Open();
        var command = connection.CreateCommand();
        command.CommandText = $"""
            IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = '{name}')
                CREATE USER [{name}] WITH SID = 0x{number}, TYPE = E;
            ALTER ROLE db_datareader ADD MEMBER [{name}];
            ALTER ROLE db_datawriter ADD MEMBER [{name}];
            """;
        await command.ExecuteNonQueryAsync();
    }
}
