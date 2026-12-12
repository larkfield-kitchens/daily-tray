# Clean up Azure

Everything of this project lives in resource groups whose names start with
`rg-larkfield`. Delete them when you stop for the day, and the costs stop too.

```
az group list --query "[?starts_with(name,'rg-larkfield')].name" -o tsv
az group delete --name rg-larkfield --yes
```

The first line shows what is still there. An empty answer means: nothing left.
