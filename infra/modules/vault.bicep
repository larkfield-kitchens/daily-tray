// The safe place for secrets, and the sites that may read them.
param name string
param readers array
param location string
param tags object = {}

resource vault 'Microsoft.KeyVault/vaults@2024-11-01' = {
  name: name
  location: location
  tags: tags
  properties: {
    tenantId: tenant().tenantId
    sku: { family: 'A', name: 'standard' }
    enableRbacAuthorization: true
    softDeleteRetentionInDays: 7
  }
}

// Built-in Azure RBAC role IDs live in roles.json so the file stays readable.
var roles = loadJsonContent('roles.json')
var secretsUser = subscriptionResourceId(
  'Microsoft.Authorization/roleDefinitions', roles.keyVaultSecretsUser)

resource mayRead 'Microsoft.Authorization/roleAssignments@2022-04-01' = [
  for reader in readers: {
    name: guid(vault.id, reader, secretsUser)
    scope: vault
    properties: {
      roleDefinitionId: secretsUser
      principalId: reader
      principalType: 'ServicePrincipal'
    }
  }
]
