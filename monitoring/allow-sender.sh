#!/bin/bash
# Lets one identity send events, and nothing else.
#   ./allow-sender.sh rg-larkfield-production CLIENT-ID
set -e
rule=$(az resource show --resource-group "$1" --name platform-events \
  --resource-type Microsoft.Insights/dataCollectionRules --query id -o tsv)
az role assignment create --assignee "$2" --scope "$rule" \
  --role "Monitoring Metrics Publisher" --output none
echo "This identity may now send events."
