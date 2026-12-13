# How a change travels

1. Every change starts as a work item in Azure Boards.
2. The branch name starts with its number: `142-vegetarian-label`.
3. The commit message ends with its number: `Show a vegetarian label AB#142`.
4. The pull request description says `Fixes AB#142`, so the work item closes
   when the change is merged.

`AB#` links a commit, a pull request description or an issue description.
It does not work in a pull request title or in a comment.

# Check before you commit

Run this once in your copy of the project:

```
git config core.hooksPath .githooks
```

From then on, Git checks every commit on your computer. Anybody can skip this
check, so GitHub checks every pull request again.
