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

@description('Adds a hidden copy of the site, to swap. Needs size P0v4 or S1.')
param staging bool = false

@description('Gives the API and the database a place of their own.')
param separateParts bool = false

@description('Lets the site ask the API. Only after the first release of the parts.')
param askApi bool = false

@description('The number of the identity that the pipeline uses. Only for the parts.')
param pipelineId string = ''

param location string = resourceGroup().location

@description('The home of the records. Our Azure agent does not work in every country.')
param recordsLocation string = 'uksouth'

var tags = { app: 'daily-tray', environment: environment }
var siteName = 'daily-tray-${suffix}-${environment}'
var settingsName = 'settings-tray-${suffix}-${environment}'
var vaultName = 'kv-tray-${suffix}-${environment == 'test' ? 'test' : 'prod'}'

// The computer we rent. All programs of one place share it.
resource plan 'Microsoft.Web/serverfarms@2024-11-01' = {
  name: 'plan-${siteName}'
  location: location
  tags: tags
  kind: 'linux'
  sku: { name: size }
  properties: { reserved: true } // "reserved" means Linux
}

module monitor 'modules/monitor.bicep' = {
  params: { suffix: suffix, environment: environment, location: recordsLocation }
}

module parts 'modules/parts.bicep' = if (separateParts) {
  params: {
    suffix: suffix
    planId: plan.id
    pipelineId: pipelineId
    insightsName: monitor.outputs.insightsName
    location: location
  }
}

module site 'modules/site.bicep' = {
  params: {
    name: siteName
    environment: environment
    planId: plan.id
    apiAddress: askApi ? parts!.outputs.apiAddress : ''
    staging: staging
    vaultName: vaultName
    settingsName: settingsName
    insightsName: monitor.outputs.insightsName
    location: location
    tags: tags
  }
}

module vault 'modules/vault.bicep' = {
  params: {
    name: vaultName
    readers: site.outputs.identities
    location: location
    tags: tags
  }
}

module settings 'modules/settings.bicep' = {
  params: {
    name: settingsName
    readers: site.outputs.identities
    notice: notice
    location: location
    tags: tags
  }
}

output address string = site.outputs.address
output vault string = vaultName
output settings string = settingsName
