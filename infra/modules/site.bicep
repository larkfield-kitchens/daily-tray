// The computer we rent, and the site that runs on it.
param name string
param environment string
param size string
param vaultName string
param settingsName string
param location string
param tags object = {}

@description('True adds a second, hidden copy of the site for the next version.')
param staging bool

var vaultEnding = az.environment().suffixes.keyvaultDns

// Settings shared by both copies of the site.
var common = {
  linuxFxVersion: 'DOTNETCORE|10.0'
  alwaysOn: true
  minTlsVersion: '1.2'
  ftpsState: 'Disabled'
  healthCheckPath: '/health'
}

var settings = [
  { name: 'Vault__Address', value: 'https://${vaultName}${vaultEnding}' }
  { name: 'AppConfiguration__Address', value: 'https://${settingsName}.azconfig.io' }
]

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
    siteConfig: union(common, {
      appSettings: concat(settings, [{ name: 'Site__Name', value: environment }])
    })
  }
}

resource next 'Microsoft.Web/sites/slots@2024-11-01' = if (staging) {
  parent: site
  name: 'staging'
  location: location
  tags: tags
  identity: { type: 'SystemAssigned' }
  properties: {
    serverFarmId: plan.id
    httpsOnly: true
    siteConfig: union(common, {
      appSettings: concat(settings, [{ name: 'Site__Name', value: 'staging' }])
    })
  }
}

// Keep Site__Name pinned to each copy rather than moving with the build.
resource stay 'Microsoft.Web/sites/config@2024-11-01' = if (staging) {
  parent: site
  name: 'slotConfigNames'
  properties: { appSettingNames: ['Site__Name'] }
}

output address string = 'https://${site.properties.defaultHostName}'
output identities array = concat(
  [site.identity.principalId], staging ? [next!.identity.principalId] : [])
