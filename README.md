# BookStoreApplication

REST API for a bookstore. ASP.NET Core 10, EF Core and PostgreSQL, running in a Docker container on Azure App Service.

Live: https://app-bookstore-3tsh8.azurewebsites.net/scalar

## What it does

- Browse books and filter by author, name, ISBN, genre, format, price or stock
- Baskets and orders. Stock is checked and updated in one query so two people can't buy the last copy
- Register/login with JWT, passwords are hashed
- Customers can only see their own users, baskets and orders. Admins can manage everything

## Running locally

You need .NET 10 and a PostgreSQL database.

```bash
cd BookstoreWebApplication1
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=bookstoreDB;Username=<user>;Password=<password>"
dotnet user-secrets set "Jwt:Key" "<at least 32 characters>"
dotnet ef database update
dotnet run
```

Docs are at http://localhost:5124/scalar. There are also example requests in `BookstoreWebApplication1.http`.

Or with Docker:

```bash
docker build -t bookstore-api .
docker run -p 8080:8080 \
  -e ConnectionStrings__DefaultConnection="Host=host.docker.internal;Port=5432;Database=bookstoreDB;Username=<user>;Password=<password>" \
  -e Jwt__Key="<at least 32 characters>" \
  bookstore-api
```

## Tests

```bash
dotnet test Bookstore.Tests
```

## Azure

Everything is in the `rg-bookstore` resource group:

- Container registry `acrbookstore3tsh8`
- PostgreSQL flexible server `psql-bookstore-3tsh8` (North Europe)
- App Service `app-bookstore-3tsh8` (Sweden Central, North Europe had no App Service quota on my subscription)

The app pulls its image from the registry with a managed identity. The connection string and JWT key are app settings, not in the repo.

The infrastructure is in `infra/main.bicep`. To deploy it:

```bash
export POSTGRES_ADMIN_PASSWORD='...' JWT_KEY='...'
az deployment group create -g rg-bookstore --parameters infra/main.bicepparam
```

## CI/CD

GitHub Actions (`.github/workflows/ci-cd.yml`). Pull requests run the tests. Pushing to main runs the tests, builds the image and pushes it to the registry, runs the migrations, deploys to App Service and checks the site is up.

It logs in to Azure with OIDC. Secrets needed: `AZURE_CLIENT_ID`, `AZURE_TENANT_ID`, `AZURE_SUBSCRIPTION_ID`, `POSTGRES_ADMIN_PASSWORD`.

## Admin users

Everyone registers as a Customer. To make someone an admin, update the database:

```sql
UPDATE "Users" SET "Role" = 'Admin' WHERE "Email" = '<email>';
```

Then log in again to get a new token.
