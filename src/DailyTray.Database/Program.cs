// Brings a database up to date, one small change at a time.
// Use: dotnet run --project src/DailyTray.Database -- "Data Source=daily-tray.db"
//
// In Azure, add the name and the number of one program that may use the orders:
//   ... -- "Server=..." daily-tray-lk7421-api CLIENT-ID

using DailyTray.Database;
using DailyTray.Kitchen;

var database = new OrderDatabase(args[0]);
var worked = await new ChangeList(database).BringUpToDate(Console.WriteLine);
if (!worked) return 1;

if (args.Length == 3)
{
    await new Visitor(database).Allow(name: args[1], clientId: Guid.Parse(args[2]));
    Console.WriteLine($"{args[1]}  may read and write the orders");
}

return 0;
