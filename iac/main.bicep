targetScope = 'subscription'

@description('The environment id')
param envId string

@description('The infrastructure source (used as the "src" tag)')
param srcKey string

@description('The PostgreSQL administrator password')
@secure()
param sqlPass string

@description('Container image for the app. Defaults to the quickstart image; no need to pass it.')
param containerImage string = 'mcr.microsoft.com/k8se/quickstart:latest'

@description('Azure region for all resources (Terraform used "East Asia")')
param location string

@description('Resource group name')
param resourceGroupName string

var commonTags = {
  environment: envId
  src: srcKey
}

var logAnalyticsWorkspaceName = 'pvsalaw${envId}'
var registryName = 'pvsaregistry${envId}'

// ---------- Resource group -------------------------------

resource rg 'Microsoft.Resources/resourceGroups@2025-04-01' = {
  name: resourceGroupName
  location: location
  tags: commonTags
}

// ---------- Container registry --------------------------------------

module acr 'acr.bicep' = {
  name: 'acr-${envId}'
  scope: rg
  params: {
    name: registryName
    location: location
    tags: commonTags
  }
}


// ---------- Managed Identity ---------------------------


module appIdentity 'app-identity.bicep' = {
  name: 'identity-${envId}'
  scope: rg
  params: {
    name: 'pvsa-razor-app-${envId}-id'
    location: location
    tags: commonTags
    acrName: acr.outputs.name
  }
}


// ---------- Log Analytics workspace ---------------------------

module law 'log-analytics.bicep' = {
  name: 'law-${envId}'
  scope: rg
  params: {
    name: logAnalyticsWorkspaceName
    location: location
    tags: commonTags
  }
}

// ---------- Container Apps environmen ----------

module appEnv 'container-app-env.bicep' = {
  name: 'appenv-${envId}'
  scope: rg
  params: {
    name: 'pvsaappenv${envId}'
    location: location
    tags: commonTags
    logAnalyticsWorkspaceName: logAnalyticsWorkspaceName
  }
}

// ---------- Container app --------------------------

module app 'container-app.bicep' = {
  name: 'app-${envId}'
  scope: rg
  params: {
    name: 'pvsa-razor-app-${envId}'
    location: location
    tags: commonTags
    environmentId: appEnv.outputs.id
    image: containerImage
    acrName: registryName
    identityId: appIdentity.outputs.id
    dbConnectionString: 'Host=${postgres.outputs.fqdn};Database=pharmapos-db;Username=psqladmino;Password=${sqlPass};Ssl Mode=Require'
  }
}

// ---------- PostgreSQL flexible server + DB + firewall -----

module postgres 'postgresql.bicep' = {
  name: 'postgres-${envId}'
  scope: rg
  params: {
    serverName: 'pharmapos-psql-${envId}a1q'
    location: location
    tags: commonTags
    administratorLogin: 'psqladmino'
    administratorPassword: sqlPass
    databaseName: 'pharmapos-db'
  }
}

// ---------- Outputs ----------------------------------------------------------

output resourceGroupName string = rg.name
output acrLoginServer string = acr.outputs.loginServer
output containerAppFqdn string = app.outputs.fqdn
output postgresFqdn string = postgres.outputs.fqdn
