// Log Analytics workspace  (from azure-law.tf)

param name string
param location string
param tags object

resource law 'Microsoft.OperationalInsights/workspaces@2026-03-01' = {
  name: name
  location: location
  tags: tags
  properties: {
    sku: {
      name: 'PerGB2018'
    }
    retentionInDays: 30
  }
}

output id string = law.id