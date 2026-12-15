// Everything that Daily Tray needs in one resource group.

@description('Where this copy is used.')
@allowed(['test', 'production'])
param environment string

@description('Your own letters and digits, because names must be unique.')
@minLength(4)
@maxLength(8)
param suffix string

@description('The size of the computer. B1 is the cheapest that stays awake.')
param size string = 'B1'

param location string = resourceGroup().location

var siteName = 'daily-tray-${suffix}-${environment}'
var vaultName = 'kv-tray-${suffix}-${environment == 'test' ? 'test' : 'prod'}'

// Ownership tags for the audit. Every resource here gets them.
var ownershipTags = {
  app: 'daily-tray'
  environment: environment
}

module site 'modules/site.bicep' = {
  params: {
    name: siteName
    environment: environment
    size: size
    vaultName: vaultName
    location: location
    tags: ownershipTags
  }
}

module vault 'modules/vault.bicep' = {
  params: {
    name: vaultName
    readerId: site.outputs.identityId
    location: location
    tags: ownershipTags
  }
}

output address string = site.outputs.address
output vault string = vaultName
