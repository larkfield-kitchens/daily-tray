# How long we keep what we build

| What | Where | How long | Why |
|---|---|---|---|
| A build of `main` | Artifacts of the run | 30 days | To go back one version |
| A release | GitHub Releases, the registry | 1 year | The audit asks about it |
| Logs and test results | Both platforms | 90 days | To look for a cause |
| The package | The package feeds | While it is used | Other builds need it |
