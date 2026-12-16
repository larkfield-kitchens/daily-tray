# An urgent repair

Start from the version that runs now, not from `main`: `main` may hold changes
that are not ready. This road carries the site. A repair of the API or the
database takes the road in `docs/release-order.md`.

```
git switch --create hotfix/7.0.1 v7.0.0
git commit -am "Show the sesame warning again"
git push --set-upstream origin hotfix/7.0.1
```

| Step | Normal road | Hotfix road |
|---|---|---|
| Every test | Yes | Yes |
| The place "test" | Yes | Skipped |
| Staging and swap | Yes | Yes |
| One person says yes | Yes | Yes |
| Waiting time | One hour | None |

Afterwards bring the repair back to `main`. The page of the run has a link for it: one
click opens the pull request, and it passes the same checks as every change.
