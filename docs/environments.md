# Daily Tray environments

| Environment | Who decides | What it proves |
|---|---|---|
| test | Automatic after build | The files start and answer in Azure |
| staging | Automatic after test | The same build works with production settings and Key Vault |
| production | One required reviewer | The verified build is ready for all 240 schools |

## Production rules on both platforms

The rules for `production` live on the environment itself in GitHub Settings and
Azure DevOps Pipelines Environments. No pipeline YAML file can switch them off:

- **Deployment approval:** one required reviewer from the approver group
  (`@larkfield-kitchens/platform` on GitHub; the project approver group in Azure DevOps).
  Self-review stays off only while working solo; as soon as two people share release duty,
  turn on `Prevent self-review` on GitHub and uncheck `Allow approvers to approve their own runs`
  in Azure DevOps.
- **Evidence before clicking Approve (never a rubber stamp):** confirm the release tag,
  the exact commit hash, green test and staging smoke tests on that build, and that the time
  is outside the 09:30-10:00 school ordering rush.
- **Branch and tag restriction:** allow only `main` and `v*` release tags
  (`Selected branches and tags` on GitHub; `Branch control` with `refs/heads/main,refs/tags/v*`
  in Azure DevOps).
- **Time controls:** keep releases out of the 09:30-10:00 ordering rush (`Business hours`
  Monday-Friday 10:00-17:00 UTC in Azure DevOps) and use a short `Wait timer` on GitHub when
  the team wants a cooling-off pause before release.
- **One release at a time:** `concurrency` in GitHub workflows and `Exclusive lock` on the
  Azure DevOps environment. Never run GitHub and Azure release pipelines against the same site
  at the same time.

## Non-secret variables

`SUFFIX` (`lk7421`) counts for the whole repository on GitHub so ordered releases can name the
API, SQL server, and website cleanly. Each GitHub environment holds the target names for that
stop alone. None of them is secret.

| Variable | Test | Staging | Production |
|---|---|---|---|
| `RESOURCE_GROUP` | `rg-larkfield-test` | `rg-larkfield-production` | `rg-larkfield-production` |
| `SITE` | `daily-tray-lk7421-test` | `daily-tray-lk7421-production` | `daily-tray-lk7421-production` |
| `SLOT` | *(empty)* | `staging` | *(empty)* |
| `ADDRESS` | `daily-tray-lk7421-test.azurewebsites.net` | `daily-tray-lk7421-production-staging.azurewebsites.net` | `daily-tray-lk7421-production.azurewebsites.net` |
| `VAULT` | `kv-tray-lk7421-test` | `kv-tray-lk7421-prod` | `kv-tray-lk7421-prod` |

`scripts/azure/trust-github.sh` also stores the three Azure identifiers as repository secrets so
workflow output masks them with stars.
