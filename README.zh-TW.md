# ghlearning-aspire-postgresql-sample

[![.NET](https://github.com/gordon-hung/ghlearning-aspire-postgresql-sample/actions/workflows/dotnet.yml/badge.svg)](https://github.com/gordon-hung/ghlearning-aspire-postgresql-sample/actions/workflows/dotnet.yml) [![Ask DeepWiki](https://deepwiki.com/badge.svg)](https://deepwiki.com/gordon-hung/ghlearning-aspire-postgresql-sample) [![codecov](https://codecov.io/gh/gordon-hung/ghlearning-aspire-postgresql-sample/graph/badge.svg)](https://codecov.io/gh/gordon-hung/ghlearning-aspire-postgresql-sample)

[English](README.md) | **繁體中文**

這是一個 .NET Aspire 範例，透過 Aspire PostgreSQL Entity Framework Core 整合（`Aspire.Npgsql.EntityFrameworkCore.PostgreSQL`）將使用者資料存放在 **PostgreSQL**。此整合會註冊 `DbContext`，並提供連線池、自動重試、健康檢查、記錄與遙測。Aspire app host 會啟動 PostgreSQL（含 pgAdmin）；Web API 啟動時會套用 EF Core migration 並建立種子使用者。

## 技術堆疊

- .NET 11 / ASP.NET Core Web API
- Aspire 17（`Aspire.Hosting.PostgreSQL`、`Aspire.Npgsql.EntityFrameworkCore.PostgreSQL`）
- Entity Framework Core 11 搭配 Npgsql 與 `EFCore.NamingConventions`（snake_case）
- MediatR 12.5.0（最後一個 Apache-2.0 版本；MediatR 13 之後需商業授權）
- BCrypt.Net-Next 密碼雜湊
- xUnit、NSubstitute 與 EF Core InMemory provider

## 專案結構

| 專案 | 職責 |
|---|---|
| `Aspire.PostgreSQLSample.AppHost` | Aspire app host。加入 `postgresdb` 伺服器（含 pgAdmin）與 `NpgsqlConnection` 資料庫，並以 `AddDotnetProject` 加入 RESTful 專案。`username`、`password` 參數來自 `appsettings.json`（本機開發用值）。 |
| `Aspire.PostgreSQLSample.ServiceDefaults` | 共用的 Aspire 預設：OpenTelemetry、健康檢查、服務探索與韌性。 |
| `Aspire.PostgreSQLSample.MigrationEntry` | `PostgresContext`、`dbo.users` 實體設定與 EF Core migration。 |
| `Aspire.PostgreSQLSample.RESTful` | Web API。套用 migration、建立 `Gordon_Hung`，並透過 MediatR 提供 `UsersController`。 |
| `Aspire.PostgreSQLSample.Core` | 應用層：MediatR handler 以及 repository、雜湊、id 產生器抽象。 |
| `Aspire.PostgreSQLSample.Repositories` | EF Core `UserRepository`、BCrypt `PasswordHasher` 與 36 進位 `UserIdGenerator`。 |
| `*.UnitTest` | Core、Repositories（EF Core InMemory，並檢查 migration 與執行時期模型一致）與 RESTful controller 的單元測試，不需要 PostgreSQL 伺服器。 |

## API

| 路由 | 說明 |
|---|---|
| `GET /api/users/new-id` | 產生新的使用者 id。 |
| `POST /api/users` | 新增使用者（`userName`、`password`），使用者名稱以小寫儲存。 |
| `GET /api/users/{id}/id` | 依 id 取得使用者。 |
| `GET /api/users/{username}/username` | 依使用者名稱取得使用者。 |
| `GET /info` | 主機資訊。 |

## 開始使用

前置需求：[.NET 11 SDK](https://dotnet.microsoft.com/download) 與容器執行環境（例如 Docker Desktop）。

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project Aspire.PostgreSQLSample.AppHost
```

新增 migration（需要 `dotnet-ef` 工具；design-time factory 會從 `Aspire.PostgreSQLSample.MigrationEntry/appsettings.json` 讀取 `ConnectionStrings:NpgsqlConnection`）：

```bash
dotnet ef migrations add <Name> --project Aspire.PostgreSQLSample.MigrationEntry
```

## 給 AI 代理

儲存庫慣例與指令請見 [AGENTS.md](AGENTS.md)。
