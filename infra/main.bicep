// Everything that Daily Tray needs in one resource group.

@description('Where this copy is used.')
@allowed(['test', 'production'])
param environment string

@description('Your own letters and digits, because names must be unique.')
@minLength(4)
@maxLength(8)
param suffix string

@description('A message at the top of the page. Empty means: no message.')
param notice string = ''

@description('The size of the computer. B1 is the cheapest that stays awake.')
param size string = 'B1'

param location string = resourceGroup().location

var tags = {
  app: 'daily-tray'
  environment: environment
}
var siteName = 'daily-tray-${suffix}-${environment}'
var settingsName = 'settings-tray-${suffix}-${environment}'
var vaultName = 'kv-tray-${suffix}-${environment == 'test' ? 'test' : 'prod'}'

module site 'modules/site.bicep' = {
  params: {
    name: siteName
    environment: environment
    size: size
    vaultName: vaultName
    settingsName: settingsName
    location: location
    tags: tags
  }
}

module vault 'modules/vault.bicep' = {
  params: {
    name: vaultName
    readerId: site.outputs.identityId
    location: location
    tags: tags
  }
}

module settings 'modules/settings.bicep' = {
  params: {
    name: settingsName
    readerId: site.outputs.identityId
    notice: notice
    location: location
    tags: tags
  }
}

output address string = site.outputs.address
output vault string = vaultName
output settings string = settingsName
