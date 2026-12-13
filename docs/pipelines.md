# When our pipelines run

| Event | Build and test (GitHub) | Daily Tray (Azure) |
|---|---|---|
| Pull request into main | runs | runs |
| New push to that pull request | cancels the older run | cancels the older run |
| Merge into main | runs, unless only docs or .md changed | the same, after any run in progress |
| Monday 05:30 UTC | runs | runs, even if nothing changed |
| By hand | Run workflow | Run pipeline |

The check that decides a merge is `ready`.
Pull requests have no path filter: a check that never starts would block the merge.
