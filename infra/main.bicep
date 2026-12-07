// Bookstore API infrastructure: Container Registry + PostgreSQL Flexible Server + App Service (Linux container).
// Deploy: see README "Infrastructure". Secrets come in as secure parameters, never stored in this repo.

@description('Short unique suffix used in globally unique resource names')
param suffix string

@description('Region for the registry and database (defaults to the resource group region)')
param location string = resourceGroup().location

@description('Region for the App Service (separate because of App Service quota on this subscription)')
param appLocation string = 'swedencentral'

@description('Image tag to run; CI/CD sets the exact commit tag on each deploy')
param imageTag string = 'latest'

param postgresAdminLogin string = 'bookstoreadmin'

@secure()
param postgresAdminPassword string

@secure()
@minLength(32)
param jwtKey string

@description('Optional developer IP allowed through the database firewall, e.g. to run migrations locally')
param clientIp string = ''

var databaseName = 'bookstoreDB'
var acrPullRoleId = '7f951dda-4ed3-4680-a7ca-43fe172d538d' // built-in AcrPull role

resource acr 'Microsoft.ContainerRegistry/registries@2023-07-01' = {
  name: 'acrbookstore${suffix}'
  location: location
  sku: { name: 'Basic' }
  properties: {
    adminUserEnabled: false // the web app pulls with its managed identity instead
  }
}

resource postgres 'Microsoft.DBforPostgreSQL/flexibleServers@2024-08-01' = {
  name: 'psql-bookstore-${suffix}'
  location: location
  sku: {
    name: 'Standard_B1ms'
    tier: 'Burstable'
  }
  properties: {
    version: '17'
    administratorLogin: postgresAdminLogin
    administratorLoginPassword: postgresAdminPassword
    storage: { storageSizeGB: 32 }
    backup: {
      backupRetentionDays: 7
      geoRedundantBackup: 'Disabled'
    }
    highAvailability: { mode: 'Disabled' }
    network: { publicNetworkAccess: 'Enabled' }
  }
}

resource database 'Microsoft.DBforPostgreSQL/flexibleServers/databases@2024-08-01' = {
  parent: postgres
  name: databaseName
  properties: {
    charset: 'UTF8'
    collation: 'en_US.utf8'
  }
}

// 0.0.0.0 is Azure's special rule for "allow Azure services" (the web app, GitHub runners use their own temporary rule)
resource allowAzure 'Microsoft.DBforPostgreSQL/flexibleServers/firewallRules@2024-08-01' = {
  parent: postgres
  name: 'AllowAllAzureServices'
  properties: {
    startIpAddress: '0.0.0.0'
    endIpAddress: '0.0.0.0'
  }
}

resource allowClient 'Microsoft.DBforPostgreSQL/flexibleServers/firewallRules@2024-08-01' = if (!empty(clientIp)) {
  parent: postgres
  name: 'AllowClientIp'
  properties: {
    startIpAddress: clientIp
    endIpAddress: clientIp
  }
}

resource plan 'Microsoft.Web/serverfarms@2024-04-01' = {
  name: 'asp-bookstore'
  location: appLocation
  kind: 'linux'
  sku: { name: 'B1' }
  properties: {
    reserved: true // required for Linux plans
  }
}

resource app 'Microsoft.Web/sites@2024-04-01' = {
  name: 'app-bookstore-${suffix}'
  location: appLocation
  kind: 'app,linux,container'
  identity: { type: 'SystemAssigned' }
  properties: {
    serverFarmId: plan.id
    httpsOnly: true
    clientAffinityEnabled: false // stateless API, no sticky sessions
    siteConfig: {
      linuxFxVersion: 'DOCKER|${acr.properties.loginServer}/bookstore-api:${imageTag}'
      acrUseManagedIdentityCreds: true
      alwaysOn: true // avoid cold starts on the demo
      minTlsVersion: '1.2'
      ftpsState: 'Disabled'
      appSettings: [
        { name: 'WEBSITES_PORT', value: '8080' }
        { name: 'WEBSITES_ENABLE_APP_SERVICE_STORAGE', value: 'false' }
        { name: 'ASPNETCORE_FORWARDEDHEADERS_ENABLED', value: 'true' } // App Service terminates TLS; trust X-Forwarded-Proto
        { name: 'Jwt__Key', value: jwtKey }
        {
          name: 'ConnectionStrings__DefaultConnection'
          value: 'Host=${postgres.properties.fullyQualifiedDomainName};Port=5432;Database=${databaseName};Username=${postgresAdminLogin};Password=${postgresAdminPassword};SSL Mode=Require'
        }
      ]
    }
  }
}

// lets the web app's managed identity pull images from the registry
resource acrPull 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(acr.id, app.id, acrPullRoleId)
  scope: acr
  properties: {
    roleDefinitionId: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', acrPullRoleId)
    principalId: app.identity.principalId
    principalType: 'ServicePrincipal'
  }
}

output appUrl string = 'https://${app.properties.defaultHostName}'
output acrLoginServer string = acr.properties.loginServer
output postgresHost string = postgres.properties.fullyQualifiedDomainName
