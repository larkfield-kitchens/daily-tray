// The computer we rent, and the site that runs on it.
param name string
param environment string
param size string
param vaultName string
param settingsName string
param location string
param tags object = {}

var vaultEnding = az.environment().suffixes.keyvaultDns

resource plan 'Microsoft.Web/serverfarms@2024-11-01' = {
  name: 'plan-${name}'
  location: location
  tags: tags
  kind: 'linux'
  sku: { name: size }
  properties: { reserved: true } // "reserved" means Linux
}

resource site 'Microsoft.Web/sites@2024-11-01' = {
  name: name
  location: location
  tags: tags
  identity: { type: 'SystemAssigned' }
  properties: {
    serverFarmId: plan.id
    httpsOnly: true
    siteConfig: {
      linuxFxVersion: 'DOTNETCORE|10.0'
      alwaysOn: true
      minTlsVersion: '1.2'
      ftpsState: 'Disabled'
      healthCheckPath: '/health'
      appSettings: [
        { name: 'Site__Name', value: environment }
        { name: 'Vault__Address', value: 'https://${vaultName}${vaultEnding}' }
        {
          name: 'AppConfiguration__Address'
          value: 'https://${settingsName}.azconfig.io'
        }
      ]
    }
  }
}

output address string = 'https://${site.properties.defaultHostName}'
output identityId string = site.identity.principalId
