# What we watch, and where it goes

| Record | Comes from | Table |
|---|---|---|
| Requests and errors | The site and the API | `AppRequests`, `AppExceptions` |
| Every step inside a request | The site and the API | `AppDependencies` |
| Every build on both platforms | `monitoring/send-event.sh` | `PlatformEvents_CL` |

The number of the commit is on both platforms the same. It joins the two sides.

Set it up once, for the group where the records live:

```
az deployment group create -g rg-larkfield-production \
  -f monitoring/events.bicep -p workspaceName=logs-tray-lk7421-production \
  --query properties.outputs.address.value -o tsv
```

The answer is the value of `EVENTS_ADDRESS` in GitHub and of `eventsAddress` in
Azure Pipelines. Then run `monitoring/allow-sender.sh` once for each platform.
