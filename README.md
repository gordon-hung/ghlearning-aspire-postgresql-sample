# ghlearning-aspire-postgresql-sample

[![.NET](https://github.com/gordon-hung/ghlearning-aspire-postgresql-sample/actions/workflows/dotnet.yml/badge.svg)](https://github.com/gordon-hung/ghlearning-aspire-postgresql-sample/actions/workflows/dotnet.yml) [![Ask DeepWiki](https://deepwiki.com/badge.svg)](https://deepwiki.com/gordon-hung/ghlearning-aspire-postgresql-sample) [![codecov](https://codecov.io/gh/gordon-hung/ghlearning-aspire-postgresql-sample/graph/badge.svg)](https://codecov.io/gh/gordon-hung/ghlearning-aspire-postgresql-sample)

**English** | [繁體中文](README.zh-TW.md)

A .NET Aspire sample that stores users in **PostgreSQL** through the Aspire PostgreSQL Entity Framework Core integration (`Aspire.Npgsql.EntityFrameworkCore.PostgreSQL`). The integration registers the `DbContext` with connection pooling, automatic retries, health checks, logging and telemetry. The Aspire app host starts PostgreSQL (with pgAdmin); the Web API applies the EF Core migrations and seeds a user at startup.

## Tech stack

- .NET 11 / ASP.NET Core Web API
- Aspire 17 (`Aspire.Hosting.PostgreSQL`, `Aspire.Npgsql.EntityFrameworkCore.PostgreSQL`)
- Entity Framework Core 11 with Npgsql and `EFCore.NamingConventions` (snake_case)
- MediatR 12.5.0 (the last Apache-2.0 release; MediatR 13+ requires a commercial licence)
- BCrypt.Net-Next for password hashing
- xUnit, NSubstitute and the EF Core InMemory provider

## Project structure

| Project | Responsibility |
|---|---|
| `Aspire.PostgreSQLSample.AppHost` | Aspire app host. Adds the `postgresdb` server (with pgAdmin) and the `NpgsqlConnection` database, then the RESTful project with `AddDotnetProject`. The `username` and `password` parameters come from `appsettings.json` (local development values). |
| `Aspire.PostgreSQLSample.ServiceDefaults` | Shared Aspire defaults: OpenTelemetry, health checks, service discovery and resilience. |
| `Aspire.PostgreSQLSample.MigrationEntry` | `PostgresContext`, the `dbo.users` entity configuration and the EF Core migrations. |
| `Aspire.PostgreSQLSample.RESTful` | Web API. Applies migrations, seeds `Gordon_Hung` and serves `UsersController` through MediatR. |
| `Aspire.PostgreSQLSample.Core` | Application layer: MediatR handlers and the repository, hasher and id generator abstractions. |
| `Aspire.PostgreSQLSample.Repositories` | EF Core `UserRepository`, BCrypt `PasswordHasher` and base-36 `UserIdGenerator`. |
| `*.UnitTest` | Unit tests for Core, Repositories (EF Core InMemory, plus a check that the migrations match the runtime model) and the RESTful controllers. No PostgreSQL server is needed. |

## API

| Route | Description |
|---|---|
| `GET /api/users/new-id` | Generate a new user id. |
| `POST /api/users` | Add a user (`userName`, `password`); the username is stored in lowercase. |
| `GET /api/users/{id}/id` | Get a user by id. |
| `GET /api/users/{username}/username` | Get a user by username. |
| `GET /info` | Host information. |

## Getting started

Prerequisites: [.NET 11 SDK](https://dotnet.microsoft.com/download) and a container runtime such as Docker Desktop.

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project Aspire.PostgreSQLSample.AppHost
```

To add a migration (requires the `dotnet-ef` tool; the design-time factory reads `ConnectionStrings:NpgsqlConnection` from `Aspire.PostgreSQLSample.MigrationEntry/appsettings.json`):

```bash
dotnet ef migrations add <Name> --project Aspire.PostgreSQLSample.MigrationEntry
```

## For AI agents

See [AGENTS.md](AGENTS.md) for repository conventions and commands.
