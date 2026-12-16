// A table for the events of GitHub and Azure DevOps, and the door to it.

@description('The workspace that keeps the records.')
param workspaceName string
param location string = 'uksouth' // the same place as the workspace

var columns = [
  { name: 'TimeGenerated', type: 'datetime' }
  { name: 'Platform', type: 'string' }
  { name: 'Name', type: 'string' }
  { name: 'Result', type: 'string' }
  { name: 'Commit', type: 'string' }
  { name: 'Person', type: 'string' }
  { name: 'Link', type: 'string' }
]

resource workspace 'Microsoft.OperationalInsights/workspaces@2023-09-01' existing = {
  name: workspaceName
}

resource table 'Microsoft.OperationalInsights/workspaces/tables@2023-09-01' = {
  parent: workspace
  name: 'PlatformEvents_CL'
  properties: {
    retentionInDays: 90
    totalRetentionInDays: 365
    schema: { name: 'PlatformEvents_CL', columns: columns }
  }
}

// The rule says what may come in, and in which table it goes.
resource door 'Microsoft.Insights/dataCollectionRules@2023-03-11' = {
  name: 'platform-events'
  location: location
  kind: 'Direct'
  dependsOn: [table]
  properties: {
    streamDeclarations: { 'Custom-PlatformEvents': { columns: columns } }
    destinations: {
      logAnalytics: [{ name: 'ours', workspaceResourceId: workspace.id }]
    }
    dataFlows: [
      {
        streams: ['Custom-PlatformEvents']
        destinations: ['ours']
        outputStream: 'Custom-PlatformEvents_CL'
      }
    ]
  }
}

// The variable EVENTS_ADDRESS gets this value on both platforms.
var start = '${door.properties.endpoints.logsIngestion}/dataCollectionRules'
var stream = 'streams/Custom-PlatformEvents?api-version=2023-01-01'
output address string = '${start}/${door.properties.immutableId}/${stream}'
output rule string = door.id
