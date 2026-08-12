# reAPIly

reAPIly is a headless CMS API for managing multi-tenant marketing sites. Each subscriber
owns one or more **sites**, each site has a tree of **pages**, each page holds
**components** (blocks such as hero sections or rich text), and each component holds
**items** (the actual content records). Authenticated subscribers manage their content
through a JWT-protected admin API, while a separate API-key-protected public API lets
front-end applications read published content. The API is built with ASP.NET Core
minimal APIs (.NET 8) and is deployable either as a normal web server or as an AWS
Lambda function behind API Gateway.

## Project structure

| Project | Responsibility |
|---|---|
| `CmsApiLambda.Api` | Minimal API host: endpoint routing, auth, Swagger, and the AWS Lambda entry point. |
| `CmsApiLambda.Application` | Business logic (services) and the AutoMapper profile that maps between entities and DTOs. |
| `CmsApiLambda.Data` | EF Core `DbContext`, entities, and migrations. |
| `CmsApiLambda.DataContracts` | Request/response DTOs and FluentValidation validators shared between the API and its consumers. |
| `CmsApiLambda.Infrastructure` | Cross-cutting option types (JWT, DB) bound from configuration. |
| `CmsApiLambda.Tests` | NUnit unit tests for the `Application` service layer, using EF Core's InMemory provider. |
| `CmsApiLambda.IntegrationTests` | NUnit + `WebApplicationFactory` tests that exercise the API end-to-end against an in-memory database. |

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- SQL Server (local or remote) for running the API against a real database — not required
  for running the test suite, which uses EF Core's InMemory provider.

## Configuration / environment variables

The API reads its configuration from environment variables (no secrets are committed to
the repository). Set these before running `dotnet run`:

| Variable | Purpose |
|---|---|
| `JWT_SECRET` | Symmetric signing key used to issue and validate JWTs. Use a long, random value. |
| `ConnectionString` | SQL Server connection string for `CmsDbContext`. |
| `ASPNETCORE_ENVIRONMENT` | Standard ASP.NET Core environment name (`Development`, etc.). |

You can set these directly in your shell, via `dotnet user-secrets`, or by adding an
untracked `CmsApiLambda.Api/Properties/launchSettings.json` override / `appsettings.Local.json`
(both are gitignored). Do not put real secrets in `appsettings.json`,
`appsettings.Development.json`, or `launchSettings.json`, since those files are committed.

## Local setup

```bash
git clone <repo-url>
cd reAPIly

# set required environment variables, e.g.
export JWT_SECRET="a-long-random-development-secret"
export ConnectionString="Server=.;Database=reapily;Trusted_Connection=True;TrustServerCertificate=True;"

dotnet restore
```

## Database migrations

Migrations live in `CmsApiLambda.Data/Migrations` and are applied against the database
pointed to by the `ConnectionString` environment variable:

```bash
# apply the latest migrations
dotnet ef database update --project CmsApiLambda.Data --startup-project CmsApiLambda.Api

# add a new migration after changing entities
dotnet ef migrations add <MigrationName> --project CmsApiLambda.Data --startup-project CmsApiLambda.Api
```

## Running the API

```bash
dotnet run --project CmsApiLambda.Api
```

By default this launches on `http://localhost:5005` and opens Swagger UI at `/swagger`.

## Running tests

```bash
dotnet test
```

This runs both the unit tests (`CmsApiLambda.Tests`) and the integration tests
(`CmsApiLambda.IntegrationTests`). Neither project requires a real database or JWT
secret: `CmsApiLambda.Tests` uses EF Core's InMemory provider directly, and
`CmsApiLambda.IntegrationTests` boots the real API host under the `Testing` environment,
which is wired (see `WebAppFactory.cs`) to swap in the InMemory provider and supply
throwaway JWT/connection-string configuration — no external services are needed.

## API / Swagger usage

Once the API is running, open `/swagger` for interactive API documentation. Two auth
schemes are exposed:

- **Bearer (JWT)** — used by the admin endpoints (`/auth`, `/sites`, `/pages`,
  `/components`, `/items`, `/dashboard`). Register or log in via `/auth`, then click
  "Authorize" in Swagger and paste the token as `Bearer {token}`.
- **API key (`X-Api-Key` header)** — used by the read-only `/public` endpoints that
  front-end apps consume to render published content. Issue a key via
  `/auth/api-keys/issue` while authenticated with a JWT.
