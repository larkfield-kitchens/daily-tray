---
name: Menu check
description: Reads the menus every school day and reports missing warnings

on:
  schedule: daily on weekdays
  workflow_dispatch:

permissions:
  contents: read
  issues: read

engine:
  id: copilot
  model: claude-haiku-5.5
max-ai-credits: 15
timeout-minutes: 10
network: defaults

tools:
  bash: ["cat"]
  github:
    toolsets: [issues]
    min-integrity: none

safe-outputs:
  create-issue:
    title-prefix: "[menu check] "
    labels: [menu]
    max: 1
---

# Check the menus

Read `src/DailyTray.Kitchen/MenuBook.cs` and
`src/Larkfield.Allergens/AllergenLabels.cs`.

Compare the ingredients of every dish with the rules for the warnings. Look for
a dish that needs a warning and does not get one.

- When you find one, create one issue. Name the dish, the ingredient and the
  warning that is missing.
- When an open issue already says the same, do nothing.
- When everything is right, do nothing.

Do not propose a code change. A person decides what happens next.
