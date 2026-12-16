# Four questions about any release

| Question | Where is the answer? | Command |
|---|---|---|
| Who asked for it? | Issue or work item behind the pull request | `gh pr view 12` |
| What tested it? | The checks of that pull request | `gh pr checks 12` |
| Who approved it? | Review, and the approval for production | `gh run view --web` |
| How do we undo it? | The version before it, still in the slot | `docs/recovery.md` |

Start at the site. `/version` gives the number of the commit. From there:

```
gh pr list --state merged --search 1a2b3c4
```

| Release | Who asked | What tested | Who approved | How to undo | Minutes |
|---|---|---|---|---|---|
| v8.1.1 | PR #109 AB#801 | ready + SBOM | Review + prod | Swap/flag | 4 min |
- Commit: `238240d` (v8.1.1) · Release run `49904440099` · PR `#14` (`AB#253`)
- Shield: `ready`, 30 tests, 88% cov, CodeQL, SBOM, Defender · audit log
- Recovery: "Swap the two copies" slot swap or flag off (`docs/recovery.md`)
