// Kudos Wall UAT environment on Azure: an App Service plan and App Service,
// Application Insights, and a serverless Azure SQL database.
// This is a record of the Azure setup the app was first deployed to. The same
// template was reused for Prod by changing the default names.
// Deploy with:
//   az deployment group create --resource-group <group> --template-file kudos-wall-uat.bicep

targetScope = 'resourceGroup'

@description('Azure region for all UAT resources')
param location string = 'uksouth'

@description('App Service name for UAT')
param appServiceName string = 'kudos-wall-app-uat'

@description('App Service Plan name for UAT')
param appServicePlanName string = 'Kudos-Wall-Plan-UAT'

@description('Application Insights name for UAT')
param appInsightsName string = 'kudos-wall-app-UAT'

@description('SQL Server name for UAT - must be globally unique')
param sqlServerName string = 'kudos-wall-db-server-UAT'

@description('SQL Database name for UAT')
param sqlDatabaseName string = 'KudosDbUAT'

@description('Temporary SQL admin login for provisioning, supplied when deploying')
param sqlAdminLogin string

@secure()
@description('Temporary SQL admin password for provisioning')
param sqlAdminPassword string

resource appInsights 'Microsoft.Insights/components@2020-02-02' = {
  name: appInsightsName
  location: location
  kind: 'web'
  properties: {
    Application_Type: 'web'
    RetentionInDays: 90
    publicNetworkAccessForIngestion: 'Enabled'
    publicNetworkAccessForQuery: 'Enabled'
  }
}

resource appServicePlan 'Microsoft.Web/serverfarms@2024-11-01' = {
  name: appServicePlanName
  location: location
  sku: {
    name: 'B1'
    tier: 'Basic'
    size: 'B1'
    family: 'B'
    capacity: 1
  }
  kind: 'app'
  properties: {
    perSiteScaling: false
    elasticScaleEnabled: false
    maximumElasticWorkerCount: 1
    reserved: false
    isSpot: false
    hyperV: false
    zoneRedundant: false
  }
}

resource appService 'Microsoft.Web/sites@2024-11-01' = {
  name: appServiceName
  location: location
  kind: 'app'
  properties: {
    serverFarmId: appServicePlan.id
    httpsOnly: true
    publicNetworkAccess: 'Enabled'
    siteConfig: {
      netFrameworkVersion: 'v7.0'
      alwaysOn: true
      http20Enabled: true
      ftpsState: 'FtpsOnly'
      minTlsVersion: '1.2'
      use32BitWorkerProcess: true
    }
  }
}

resource sqlServer 'Microsoft.Sql/servers@2024-11-01-preview' = {
  name: sqlServerName
  location: location
  properties: {
    administratorLogin: sqlAdminLogin
    administratorLoginPassword: sqlAdminPassword
    version: '12.0'
    minimalTlsVersion: '1.2'
    publicNetworkAccess: 'Enabled'
    restrictOutboundNetworkAccess: 'Disabled'
  }
}

resource sqlDatabase 'Microsoft.Sql/servers/databases@2024-11-01-preview' = {
  parent: sqlServer
  name: sqlDatabaseName
  location: location
  sku: {
    name: 'GP_S_Gen5'
    tier: 'GeneralPurpose'
    family: 'Gen5'
    capacity: 1
  }
  kind: 'v12.0,user,vcore,serverless'
  properties: {
    collation: 'SQL_Latin1_General_CP1_CI_AS'
    catalogCollation: 'SQL_Latin1_General_CP1_CI_AS'
    maxSizeBytes: 34359738368
    zoneRedundant: false
    readScale: 'Disabled'
    autoPauseDelay: 120
    requestedBackupStorageRedundancy: 'Local'
    minCapacity: json('0.5')
    isLedgerOn: false
    availabilityZone: 'NoPreference'
  }
}

output appServiceId string = appService.id
output sqlServerId string = sqlServer.id
output sqlDatabaseId string = sqlDatabase.id
output appInsightsId string = appInsights.id
