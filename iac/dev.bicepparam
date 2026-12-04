using 'main.bicep'

param envId = 'dev'
param srcKey = 'bicep'
param location = 'eastasia'
param resourceGroupName = 'pvsa-rg'

param sqlPass = readEnvironmentVariable('SQL_PASS')