# Switches to practise with

They make the app sick on purpose. All are off. Set them as settings of the site
in Azure, or in front of `dotnet run`. Never set them in production without a plan.

| Setting | What it does | What you then see |
|---|---|---|
| `Practice__SlowRecipeMilliseconds` = 400 | Every dish waits | Slow pages, calm processor |
| `Practice__BusyMilliseconds` = 200 | Every menu works | High CPU, then slow pages |
| `Practice__LeakMegabytes` = 5 | Every menu keeps memory | Memory goes up, then a restart |
| `Practice__FailOneIn` = 10 | One menu in ten fails | Error 500, nothing else moves |
