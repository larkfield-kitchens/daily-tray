#!/bin/bash
# Lets one GitHub environment sign in to Azure without a password.
#   ./trust-github.sh OWNER/REPOSITORY test rg-larkfield-test
set -e
repository=$1; environment=$2; group=$3

# An identity for the workflow. It has no password, and it needs none.
app_name=${AZURE_APP_NAME:-daily-tray-github}
app=$(az ad app list --display-name "$app_name" --query "[0].appId" -o tsv)
if [ -z "$app" ]; then
  app=$(az ad app create --display-name "$app_name" --query appId -o tsv)
  sp=$(az ad sp create --id "$app" --query id -o tsv)
else
  sp=$(az ad sp show --id "$app" --query id -o tsv)
fi

# The names can change, so GitHub also writes the two numbers behind them.
owner=$(gh api "repos/$repository" --jq '"\(.owner.login)@\(.owner.id)"')
name=$(gh api "repos/$repository" --jq '"\(.name)@\(.id)"')

# The rule: trust a note from GitHub for this repository and this environment.
rule="daily-tray-$environment"
if ! az ad app federated-credential show --id "$app" \
  --federated-credential-id "$rule" --output none 2>/dev/null; then
  az ad app federated-credential create --id "$app" --output none --parameters "{
    \"name\": \"$rule\",
    \"issuer\": \"https://token.actions.githubusercontent.com\",
    \"subject\": \"repo:$owner/$name:environment:$environment\",
    \"audiences\": [\"api://AzureADTokenExchange\"]
  }"
fi

# What the identity may do: work inside one resource group, and nothing else.
# The second role lets the Bicep files say who may read the vault.
scope=$(az group show --name "$group" --query id -o tsv)
for role in "Contributor" "Role Based Access Control Administrator"; do
  az role assignment create --assignee-object-id "$sp" \
    --assignee-principal-type ServicePrincipal \
    --role "$role" --scope "$scope" --output none
done

# The workflow needs three numbers. None of them is a password, and none opens
# a door. GitHub keeps them with the secrets, so that no output shows them.
gh secret set AZURE_CLIENT_ID --repo "$repository" --body "$app"
gh secret set AZURE_TENANT_ID --repo "$repository" \
  --body "$(az account show --query tenantId -o tsv)"
gh secret set AZURE_SUBSCRIPTION_ID --repo "$repository" \
  --body "$(az account show --query id -o tsv)"

echo "GitHub may now deploy $repository to $environment. Wait one minute."
