param location string = resourceGroup().location

resource menus 'Microsoft.Storage/storageAccounts@2023-05-01' = {
  name: 'menus${uniqueString(resourceGroup().id)}'
  location: location
  sku: { name: 'Standard_LRS' }
  kind: 'StorageV2'
  properties: {
    allowBlobPublicAccess: true
    minimumTlsVersion: 'TLS1_0'
    supportsHttpsTrafficOnly: false
  }
}
