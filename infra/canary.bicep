// The site in a container, ready to run two versions side by side.

@description('A public image, such as ghcr.io/OWNER/daily-tray:7.0.0')
param image string

@description('The version inside that image, with dashes: v7-0-0')
param version string

param location string = resourceGroup().location

resource place 'Microsoft.App/managedEnvironments@2025-01-01' = {
  name: 'daily-tray-containers'
  location: location
  properties: {}
}

resource site 'Microsoft.App/containerApps@2025-01-01' = {
  name: 'daily-tray-canary'
  location: location
  properties: {
    managedEnvironmentId: place.id
    configuration: {
      // "Multiple" keeps the old version alive next to the new one.
      activeRevisionsMode: 'Multiple'
      ingress: { external: true, targetPort: 8080 }
    }
    template: {
      revisionSuffix: version
      containers: [
        {
          name: 'site'
          image: image
          resources: { cpu: json('0.25'), memory: '0.5Gi' }
          env: [{ name: 'Site__Name', value: 'canary' }]
        }
      ]
      scale: { minReplicas: 1, maxReplicas: 2 }
    }
  }
}

output address string = 'https://${site.properties.configuration.ingress.fqdn}'
