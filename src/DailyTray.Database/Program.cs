// Brings a database up to date, one small change at a time.
// Use: dotnet run --project src/DailyTray.Database -- "Data Source=daily-tray.db"

using DailyTray.Database;
using DailyTray.Kitchen;

var changes = new ChangeList(new OrderDatabase(args[0]));
await changes.BringUpToDate(Console.WriteLine);
