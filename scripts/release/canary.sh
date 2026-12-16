#!/bin/bash
# Gives a new version to more and more schools, and stops on a bad signal.
#   ./canary.sh rg-larkfield ghcr.io/OWNER/daily-tray:7.1.0 v7-1-0
# Extra words at the end go to Azure as they are, for example --set-env-vars.
set -e
group=$1; image=$2; version=$3
app=daily-tray-canary

share() { az containerapp ingress traffic set --name $app --resource-group "$group" \
  --revision-weight "$@" --output none --only-show-errors; }

address=https://$(az containerapp show --name $app --resource-group "$group" \
  --query properties.configuration.ingress.fqdn --output tsv)
old=$(az containerapp revision list --name $app --resource-group "$group" \
  --query "[?properties.trafficWeight > \`0\`].name | [0]" --output tsv)
new=$app--$version

# Hold everybody on the old version, then start the new one without visitors.
share "$old=100"
az containerapp update --name $app --resource-group "$group" \
  --image "$image" --revision-suffix "$version" \
  --output none --only-show-errors "${@:4}"

for percent in 10 50 100; do
  echo "--- $percent percent of the visitors get $version"
  share "$old=$((100 - percent))" "$new=$percent"

  if ! dotnet run tools/compare.cs "$address" 200; then
    share "$old=100" "$new=0"
    echo "Everybody is back on the old version."
    exit 1
  fi
done
