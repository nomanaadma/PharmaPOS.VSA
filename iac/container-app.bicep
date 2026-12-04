// Container App  (from azure-container-apps.tf)
//
// Bicep owns the app's configuration (registry, secrets, env vars).
// The app workflow only changes the image.

param name string
param location string
param tags object

@description('Resource ID of the Container Apps environment')
param environmentId string

@description('Container image to run')
param image string

@description('Name of the container registry in the same resource group')
param acrName string

@description('Database connection string')
@secure()
param dbConnectionString string

param aspnetEnvironment string = 'Development'

resource acr 'Microsoft.ContainerRegistry/registries@2025-11-01' existing = {
  name: acrName
}

resource app 'Microsoft.App/containerApps@2026-07-01' = {
  name: name
  location: location
  tags: tags
  properties: {
    managedEnvironmentId: environmentId
    configuration: {
      activeRevisionsMode: 'Single'
      secrets: [
        {
          name: 'acr-password'
          value: acr.listCredentials().passwords[0].value
        }
        {
          name: 'db-connection'
          value: dbConnectionString
        }
      ]
      registries: [
        {
          server: acr.properties.loginServer
          username: acr.listCredentials().username
          passwordSecretRef: 'acr-password'
        }
      ]
      ingress: {
        external: true
        targetPort: 8080
        allowInsecure: false
        traffic: [
          {
            latestRevision: true
            weight: 100
            label: 'primary'
          }
        ]
      }
    }
    template: {
      scale: {
        minReplicas: 1
        maxReplicas: 2
      }
      containers: [
        {
          name: name
          image: image
          resources: {
            cpu: json('0.25')
            memory: '0.5Gi'
          }
          env: [
            {
              name: 'ASPNETCORE_ENVIRONMENT'
              value: aspnetEnvironment
            }
            {
              name: 'ASPNETCORE_URLS'
              value: 'http://+:8080'
            }
            {
              name: 'ConnectionStrings__DefaultConnection'
              secretRef: 'db-connection'
            }
          ]
        }
      ]
    }
  }
}

output id string = app.id
output fqdn string = app.properties.configuration.ingress.fqdn