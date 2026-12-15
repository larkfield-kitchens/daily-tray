# Changing the database

One change to a table takes three releases, because for a while the old and the
new version of the app run side by side. The database always goes first.

| Release | Database | App |
|---|---|---|
| 1. Add | New columns, and they may be empty | Writes both, reads what is there |
| 2. Move | Fills the new columns of old orders | Knows only the new columns |
| 3. Remove | Drops the old column | Needs no change |

Going back with the app works after release 1 and after release 2. After
release 3 the app of release 1 looks for a column that is gone. Swapping the
site back does not bring the column back.

Try it on your own computer:

```
dotnet run --project src/DailyTray.Database -- "Data Source=daily-tray.db"
```
