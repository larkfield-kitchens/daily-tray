# Daily Tray

The lunch-ordering app of Larkfield Kitchens. A school opens the page, sees the
menu of the day with its allergen warnings, and orders its lunches.

## Run it

You need the .NET 10 SDK. In this folder, type:

```
dotnet run --project src/DailyTray.Web
```

Then open http://localhost:5080 in your browser.

## Test it

```
dotnet test
```

## Before you share a change

Open school 1: the falafel wrap must say Contains sesame.

## What is in the folder

| Folder | What it holds |
|---|---|
| `src/DailyTray.Web` | The site that schools see |
| `src/DailyTray.Kitchen` | The menus, the orders and their rules |
| `src/DailyTray.Api` | The door for other programs that ask the kitchen |
| `src/DailyTray.Database` | Brings the database up to date, step by step |
| `src/Larkfield.Allergens` | The allergen warnings, shared by everything |
| `tests` | The tests |
| `tools/EventReceiver` | A small program that receives events and lists them |

## Who owns what

The platform team reviews every change outside `src/Larkfield.Allergens`. Changes to the allergen warnings there are reviewed by the food-safety team alone. See [CODEOWNERS](.github/CODEOWNERS). For what changed and when, see [CHANGELOG.md](CHANGELOG.md).
