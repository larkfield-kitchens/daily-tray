// The site that schools see, and its hidden copy for the next version.
param name string
param environment string
param planId string
param vaultName string
param settingsName string
param insightsName string
param location string
param tags object = {}

@description('True adds a second, hidden copy of the site for the next version.')
param staging bool

@description('The address of the API. Empty means: the site does that work itself.')
param apiAddress string = ''

resource insights 'Microsoft.Insights/components@2020-02-02' existing = {
  name: insightsName
}

// The same in every country: .vault.azure.net
var vaultEnding = az.environment().suffixes.keyvaultDns

// What both copies of the site have in common.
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
  { name: 'Api__Address', value: apiAddress }
  {
    name: 'APPLICATIONINSIGHTS_CONNECTION_STRING'
    value: insights.properties.ConnectionString
  }
]

resource site 'Microsoft.Web/sites@2024-11-01' = {
  name: name
  location: location
  tags: tags
  identity: { type: 'SystemAssigned' }
  properties: {
    serverFarmId: planId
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
    serverFarmId: planId
    httpsOnly: true
    siteConfig: union(common, {
      appSettings: concat(settings, [{ name: 'Site__Name', value: 'staging' }])
    })
  }
}

// The name belongs to the place, not to the version. It stays during a swap.
resource stay 'Microsoft.Web/sites/config@2024-11-01' = if (staging) {
  parent: site
  name: 'slotConfigNames'
  properties: { appSettingNames: ['Site__Name'] }
}

output address string = 'https://${site.properties.defaultHostName}'
output identities array = concat(
  [site.identity.principalId], staging ? [next!.identity.principalId] : [])
