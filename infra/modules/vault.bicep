// The safe place for secrets, and the one site that may read them.
param name string
param readerId string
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

resource mayRead 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(vault.id, readerId, secretsUser)
  scope: vault
  properties: {
    roleDefinitionId: secretsUser
    principalId: readerId
    principalType: 'ServicePrincipal'
  }
}
