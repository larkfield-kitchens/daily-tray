#!/bin/bash
# Brings the database in Azure up to date, and lets the API use it.
#   ./database.sh rg-larkfield-production lk7421
# Run it in a folder that holds the unpacked DailyTray.Database.zip.
set -e
group=$1; suffix=$2
api=daily-tray-$suffix-api

# Azure keeps the number of the identity next to the API.
resource=$(az webapp show --resource-group "$group" --name "$api" --query id -o tsv)
number=$(az resource show --query properties.clientId -o tsv --ids \
  "$resource/providers/Microsoft.ManagedIdentity/identities/default")

server=sql-tray-$suffix.database.windows.net
dotnet DailyTray.Database.dll \
  "Server=$server;Database=orders;Connect Timeout=90" "$api" "$number"
