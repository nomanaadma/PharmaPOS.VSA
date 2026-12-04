// Azure Container Registry  (from acr.tf)

@description('Registry name: 5-50 characters, letters and numbers only, globally unique')
@minLength(5)
@maxLength(50)
param name string

param location string
param tags object

resource acr 'Microsoft.ContainerRegistry/registries@2025-11-01' = {
  name: name
  location: location
  tags: tags
  sku: {
    name: 'Standard'
  }
  properties: {
    adminUserEnabled: true
    publicNetworkAccess: 'Enabled'
  }
}

output id string = acr.id
output name string = acr.name
output loginServer string = acr.properties.loginServer
