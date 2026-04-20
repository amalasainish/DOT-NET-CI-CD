# TaxiBookingSystem CI/CD Setup (Azure DevOps)

This guide helps you run the pipeline in [azure-pipelines.yml](azure-pipelines.yml) end-to-end:
- Build and test .NET solution
- Deploy API to Azure App Service
- Run DB-up SQL scripts on Azure SQL

## 1. Prerequisites

- Azure DevOps organization and project
- Source code pushed to Azure Repos (or connected Git repo)
- Azure subscription access (trial/student/pay-as-you-go)
- Azure resources:
  - App Service Web App
  - Azure SQL Server + Azure SQL Database

## 2. Create Azure Service Connection

In Azure DevOps:

1. Open `Project Settings` -> `Service connections`
2. Click `New service connection`
3. Select `Azure Resource Manager`
4. Choose `Service principal (automatic)`
5. Scope level: `Subscription`
6. Select your subscription and (optionally) resource group
7. Name it (example: `sc-taxi-prod`)
8. Enable `Grant access permission to all pipelines`
9. Save

Use this name as:
- `azureServiceConnection` in [azure-pipelines.yml](azure-pipelines.yml)

## 3. Create Azure Resources

### App Service

1. Azure Portal -> Create `Web App`
2. Runtime stack: `.NET 8`
3. Note app name (example: `taxi-booking-api`)

Set this value in pipeline variable:
- `webAppName`

### Azure SQL

1. Azure Portal -> Create `SQL server`
2. Create `SQL database` named `TaxiBookingDb` (or your choice)
3. In SQL server networking, allow Azure services access

Set these values in pipeline variables:
- `sqlServerName` (example: `myserver.database.windows.net`)
- `sqlDatabaseName` (example: `TaxiBookingDb`)
- `sqlUserName` (SQL admin user)
- `SqlPassword` (secret variable in pipeline)

## 4. Create Pipeline and Variables

1. In Azure DevOps, open `Pipelines` -> `New pipeline`
2. Select your repository
3. Choose `Existing Azure Pipelines YAML file`
4. Select [azure-pipelines.yml](azure-pipelines.yml)
5. Click `Run`

Before first real run, open pipeline `Edit` -> `Variables` and configure:

- `azureServiceConnection` = your service connection name
- `webAppName` = your app service name
- `sqlServerName` = your SQL server FQDN
- `sqlDatabaseName` = your DB name
- `sqlUserName` = SQL login user
- `SqlPassword` = SQL login password (mark as secret)

Notes:
- `SqlPassword` is read via `$(SqlPassword)` and mapped to `sqlPassword` in YAML.
- Keep all secrets in pipeline variables or variable groups, not in source files.

## 5. First Run Expectations

The pipeline runs 3 stages:

1. `Build`
- Restore, build, test, publish API
- Publishes artifact `drop` containing API package and SQL scripts

2. `Deploy`
- Deploys `taxi-api.zip` to App Service via `AzureWebApp@1`

3. `Database`
- Runs scripts in order using `SqlAzureDacpacDeployment@1`
  - `001_CreateTables.sql`
  - `002_SeedData.sql`
  - `003_AddIndexes.sql`

Scripts are idempotent and tracked in `dbo.SchemaVersions`.

## 6. Common Issues and Fixes

### Service connection unauthorized
- Re-open service connection and verify access to subscription/resource group.
- Ensure `Grant access permission to all pipelines` is enabled.

### SQL task cannot connect
- Verify SQL firewall/networking allows Azure services.
- Confirm `sqlServerName`, `sqlUserName`, and secret `SqlPassword`.

### Web app deployment fails
- Confirm `webAppName` matches exact App Service name.
- Check App Service exists in the same subscription used by service connection.

### No tests found
- Current solution may not include test projects yet.
- `dotnet test` will still run; add tests later under a dedicated test project.

## 7. Optional Hardening

- Split stages by environment (Dev, QA, Prod)
- Add manual approval checks before Prod stage
- Move SQL credentials to Azure Key Vault and use `AzureKeyVault@2`
- Add health check after deployment
