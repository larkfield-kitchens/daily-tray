// The database and the API, each on its own. The site then asks the API.

param suffix string
param planId string
param location string
param insightsName string

@description('The identity of the pipeline. It may change the tables.')
param pipelineId string

resource insights 'Microsoft.Insights/components@2020-02-02' existing = {
  name: insightsName
}

resource api 'Microsoft.Web/sites@2024-11-01' = {
  name: 'daily-tray-${suffix}-api'
  location: location
  identity: { type: 'SystemAssigned' }
  properties: {
    serverFarmId: planId
    httpsOnly: true
    siteConfig: {
      linuxFxVersion: 'DOTNETCORE|10.0'
      alwaysOn: true
      minTlsVersion: '1.2'
      healthCheckPath: '/health'
      appSettings: [
        {
          name: 'Database__Address'
          value: 'Server=${server.properties.fullyQualifiedDomainName};Database=orders'
        }
        {
          name: 'APPLICATIONINSIGHTS_CONNECTION_STRING'
          value: insights.properties.ConnectionString
        }
      ]
    }
  }
}

// Only identities can sign in. This server has no password at all.
resource server 'Microsoft.Sql/servers@2023-08-01' = {
  name: 'sql-tray-${suffix}'
  location: location
  properties: {
    minimalTlsVersion: '1.2'
    administrators: {
      administratorType: 'ActiveDirectory'
      principalType: 'Application'
      login: 'daily-tray-pipeline'
      sid: pipelineId
      tenantId: tenant().tenantId
      azureADOnlyAuthentication: true
    }
  }
}

// The free offer: no costs up to a limit, then it sleeps until next month.
resource orders 'Microsoft.Sql/servers/databases@2023-08-01' = {
  parent: server
  name: 'orders'
  location: location
  sku: { name: 'GP_S_Gen5_1' }
  properties: {
    useFreeLimit: true
    freeLimitExhaustionBehavior: 'AutoPause'
    autoPauseDelay: 60
    minCapacity: json('0.5')
  }
}

// Lets computers inside Azure reach the server. They still need an identity.
resource fromAzure 'Microsoft.Sql/servers/firewallRules@2023-08-01' = {
  parent: server
  name: 'FromAzure'
  properties: { startIpAddress: '0.0.0.0', endIpAddress: '0.0.0.0' }
}

output apiAddress string = 'https://${api.properties.defaultHostName}'
