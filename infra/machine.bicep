// One small Windows computer that corrects itself. Only for lesson practice.
// It prints the orders, so its clock must be right.

param location string = resourceGroup().location
param user string = 'larkfield'
param size string = 'Standard_D2als_v7'

@description('The time zone that must be set, with the name that Azure uses.')
param zone string = '(UTC+00:00) Dublin, Edinburgh, Lisbon, London'

@description('A random password that nobody knows. Nobody signs in here.')
@secure()
param password string = newGuid()

resource network 'Microsoft.Network/virtualNetworks@2024-05-01' = {
  name: 'kitchen-network'
  location: location
  properties: {
    addressSpace: { addressPrefixes: ['10.0.0.0/24'] }
    subnets: [{ name: 'machines', properties: { addressPrefix: '10.0.0.0/24' } }]
  }
}

resource card 'Microsoft.Network/networkInterfaces@2024-05-01' = {
  name: 'kitchen-network-card'
  location: location
  properties: {
    ipConfigurations: [
      {
        name: 'inside'
        properties: { subnet: { id: network.properties.subnets[0].id } }
      }
    ]
  }
}

resource machine 'Microsoft.Compute/virtualMachines@2024-07-01' = {
  name: 'kitchen-printer'
  location: location
  identity: { type: 'SystemAssigned' }
  properties: {
    hardwareProfile: { vmSize: size }
    storageProfile: {
      imageReference: {
        publisher: 'MicrosoftWindowsServer'
        offer: 'WindowsServer'
        sku: '2022-datacenter-azure-edition-core-smalldisk'
        version: 'latest'
      }
      osDisk: { createOption: 'FromImage', deleteOption: 'Delete' }
    }
    osProfile: {
      computerName: 'kitchen-printer'
      adminUsername: user
      adminPassword: password
    }
    networkProfile: { networkInterfaces: [{ id: card.id }] }
  }
}

// The program on the machine that checks the settings.
resource checker 'Microsoft.Compute/virtualMachines/extensions@2024-07-01' = {
  parent: machine
  name: 'AzurePolicyforWindows'
  location: location
  properties: {
    publisher: 'Microsoft.GuestConfiguration'
    type: 'ConfigurationforWindows'
    typeHandlerVersion: '1.0'
    autoUpgradeMinorVersion: true
    enableAutomaticUpgrade: true
  }
}

// What must be true. "ApplyAndAutoCorrect" sets it again when somebody changed it.
resource clock 'Microsoft.GuestConfiguration/guestConfigurationAssignments@2024-04-05' = {
  name: 'SetWindowsTimeZone'
  scope: machine
  location: location
  dependsOn: [checker]
  properties: {
    guestConfiguration: {
      name: 'SetWindowsTimeZone'
      version: '1.*'
      assignmentType: 'ApplyAndAutoCorrect'
      configurationParameter: [
        { name: '[WindowsTimeZone]WindowsTimeZone1;TimeZone', value: zone }
      ]
    }
  }
}
