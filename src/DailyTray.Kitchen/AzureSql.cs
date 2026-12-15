using System.Diagnostics.CodeAnalysis;
using Azure.Core;
using Azure.Identity;
using Microsoft.Data.SqlClient;

namespace DailyTray.Kitchen;

// Signs in to Azure SQL with the identity of the program. There is no password.
// It needs a real Azure, so the tests of the pipeline do not count it.
[ExcludeFromCodeCoverage]
public static class AzureSql
{
    private static readonly DefaultAzureCredential Identity = new();

    public static SqlConnection Connect(string address) => new(address)
    {
        AccessTokenCallback = async (_, cancel) =>
        {
            var place = new TokenRequestContext(
                ["https://database.windows.net/.default"]);
            var note = await Identity.GetTokenAsync(place, cancel);
            return new SqlAuthenticationToken(note.Token, note.ExpiresOn);
        },
    };
}
