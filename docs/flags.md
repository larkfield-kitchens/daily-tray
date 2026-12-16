# Switches for new features

The code of a new feature travels to production switched off. Then we show it
to more and more schools, without a new release.

| Step | Who sees it | How long |
|---|---|---|
| 1 | The five pilot schools: 3, 17, 42, 101, 188 | One week |
| 2 | Ten percent of all schools | Two days |
| 3 | Everybody | Two weeks |
| 4 | Remove the switch and the old code | The same month |

Every switch has an owner and an end date. One that stays forever is a second
version of the app that nobody tests.

| Switch | Owner | Ends on |
|---|---|---|
| `TasteOfTheWeek` | Nadia Okafor | 2027-02-01 |
| `ShowDriver` | Nadia Okafor | 2027-03-01 |

The switches live in Azure App Configuration. They are not in the Bicep files:
otherwise the next deployment would turn every switch back to its first value.
On your own computer they are in `appsettings.Development.json`. Azure never reads
that file: a switch that is in a file would win over the one in Azure.
