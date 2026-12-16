// The place where the app and both platforms keep their records.
param suffix string
param environment string
param location string

resource workspace 'Microsoft.OperationalInsights/workspaces@2023-09-01' = {
  name: 'logs-tray-${suffix}-${environment}'
  location: location
  properties: {
    sku: { name: 'PerGB2018' }
    retentionInDays: 90
    workspaceCapping: { dailyQuotaGb: 1 } // a ceiling for the costs
  }
}

resource insights 'Microsoft.Insights/components@2020-02-02' = {
  name: 'insights-tray-${suffix}-${environment}'
  location: location
  kind: 'web'
  properties: {
    Application_Type: 'web'
    WorkspaceResourceId: workspace.id
  }
}

output insightsName string = insights.name
