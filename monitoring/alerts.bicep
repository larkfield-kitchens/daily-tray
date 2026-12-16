// Two alerts. Each one means: somebody must do something now.

@description('The workspace that keeps the records.')
param workspaceName string

@description('The mailbox of the person on call.')
param email string
param location string = 'uksouth' // the same place as the workspace

resource workspace 'Microsoft.OperationalInsights/workspaces@2023-09-01' existing = {
  name: workspaceName
}

resource onCall 'Microsoft.Insights/actionGroups@2023-01-01' = {
  name: 'person-on-call'
  location: 'global'
  properties: {
    enabled: true
    groupShortName: 'on-call'
    emailReceivers: [
      { name: 'on-call', emailAddress: email, useCommonAlertSchema: true }
    ]
  }
}

var alerts = [
  {
    name: 'A build on main failed'
    severity: 2
    query: 'PlatformEvents_CL | where Result == "failure"'
  }
  {
    // The promise of the load test: 95 of 100 answers within 800 milliseconds.
    name: 'The site is slow for schools'
    severity: 1
    query: '''
      AppRequests
      | where AppRoleName == "daily-tray-web"
      | summarize Asked = count(), Within95 = percentile(DurationMs, 95)
      | where Asked > 20 and Within95 > 800
    '''
  }
]

// Looks every five minutes. It writes one mail when the trouble starts, and
// one when it is over. In between it stays quiet.
resource rules 'Microsoft.Insights/scheduledQueryRules@2023-12-01' = [
  for alert in alerts: {
    name: alert.name
    location: location
    kind: 'LogAlert'
    properties: {
      severity: alert.severity
      scopes: [workspace.id]
      evaluationFrequency: 'PT5M'
      windowSize: 'PT10M'
      autoMitigate: true
      criteria: {
        allOf: [
          {
            query: alert.query
            timeAggregation: 'Count'
            operator: 'GreaterThan'
            threshold: 0
          }
        ]
      }
      actions: { actionGroups: [onCall.id] }
    }
  }
]
