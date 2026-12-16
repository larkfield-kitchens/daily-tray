# When something breaks

## Ask the Observability Agent

1. "Which requests of daily-tray-web were slow since 10:00, and since which version?"
2. "What changed in the hour before that?"
3. "Show the query behind this answer."

Check three things before you believe an answer: the time it looked at, the part
it looked at, and whether you can repeat the number with your own query.

## What the SRE Agent may do

| It wants to | Rule | Why |
|---|---|---|
| Read records, metrics and settings | Alone | Nothing changes |
| Write its findings in a work item | Alone | Easy to undo |
| Swap back to the version before | Asks first | Every school feels it |
| Restart a site | Asks first | Open orders can be lost |
| Change the database or the vault | Never | We cannot undo it |

Its identity gets the role Reader on `rg-larkfield-production`. For "swap back"
a person gives it the role Website Contributor on that one site.

## Before you say yes

A finding needs a **time**, a **change** and **evidence**. If one is missing, ask.
You approve an action, not a story: what exactly happens, and how do we undo it?
