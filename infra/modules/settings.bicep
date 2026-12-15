// The store for settings, and the sites that may read them.
param name string
param readers array
param notice string
param location string
param tags object = {}

resource store 'Microsoft.AppConfiguration/configurationStores@2024-06-01' = {
  name: name
  location: location
  tags: tags
  sku: { name: 'free' }
}

resource noticeKv 'Microsoft.AppConfiguration/configurationStores/keyValues@2024-06-01' = {
  parent: store
  name: 'Site:Notice'
  properties: { value: notice }
}

// Built-in Azure RBAC role IDs live in roles.json so the file stays readable.
var roles = loadJsonContent('roles.json')
var dataReader = subscriptionResourceId(
  'Microsoft.Authorization/roleDefinitions', roles.appConfigurationDataReader)

resource mayRead 'Microsoft.Authorization/roleAssignments@2022-04-01' = [
  for reader in readers: {
    name: guid(store.id, reader, dataReader)
    scope: store
    properties: {
      roleDefinitionId: dataReader
      principalId: reader
      principalType: 'ServicePrincipal'
    }
  }
]
