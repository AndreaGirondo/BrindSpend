# BlindSpend

[![CI](https://github.com/AndreaGirondo/BrindSpend/actions/workflows/ci.yml/badge.svg)](https://github.com/AndreaGirondo/BrindSpend/actions/workflows/ci.yml)

**A privacy-first AI budgeting app: ask questions about your spending in plain language, and get answers from your real bank data — without the AI ever seeing that data.**

> "How much did I spend on restaurants this month?" · "Can I afford a weekend in Prague?"

> 🚧 Work in progress — see [Status](#status).

## How it works

The language model only understands the question and picks which function to call. The .NET API runs the calculation on its own database, and only an aggregated, rounded result goes back to the model.

| Level | What the AI can see |
|---|---|
| **Always** | The user's question, the category list, the functions it is allowed to call |
| **Filtered** | Aggregated, rounded totals (e.g. "≈ €310 on restaurants") — every send recorded in a transparency log |
| **Never** | Individual transactions, exact amounts, IBANs, names, raw bank labels, real balance |

- The model never writes SQL: it can only call **typed C# functions** such as `GetSpending(category, period)`.
- Everything sent to the model goes through a single `PrivacyFilter`, and every send is logged so the user can see exactly what the AI received.
- IBANs are masked (`FR76 •••• 1234`) as soon as they leave the bank provider.

## Architecture

Clean Architecture, four projects — dependencies only point inward:

```
src/BlindSpend.Domain          entities and business rules — depends on nothing
src/BlindSpend.Application     use cases and interfaces (IBankDataProvider, ...)
src/BlindSpend.Infrastructure  EF Core, bank providers, AI clients
src/BlindSpend.Api             ASP.NET Core controllers, dependency injection
tests/BlindSpend.UnitTests     xUnit tests
```

C4 diagrams, data model and sequence diagrams: [`docs/architecture`](docs/architecture/README.md).

## Tech stack

- **Back end:** C# / .NET 10, ASP.NET Core Web API, Entity Framework Core, PostgreSQL
- **AI:** Microsoft.Extensions.AI (`IChatClient`) — Ollama locally, an Azure-hosted model in production; ML.NET for local categorisation
- **Bank data:** Tink sandbox (PSD2), behind `IBankDataProvider`, plus a fake provider for demos
- **Front end:** React + TypeScript *(planned)*
- **Tests & CI:** xUnit, GitHub Actions (format check, build with warnings as errors, tests)
- **Cloud:** local-first and Azure-ready — Aspire, then Azure Container Apps *(planned)*

## Getting started

Requires the .NET SDK version pinned in [`global.json`](global.json) and Docker.

```powershell
dotnet build
dotnet test        # integration tests start a throwaway PostgreSQL container: Docker must be running
```

To run the API against a local database:

```powershell
# 1. Start PostgreSQL (local development only)
docker run -d --name blindspend-db -p 5432:5432 -e POSTGRES_USER=blindspend -e POSTGRES_PASSWORD=blindspend -e POSTGRES_DB=blindspend postgres:17-alpine

# 2. Store the connection string in user-secrets (never in appsettings)
dotnet user-secrets init --project src/BlindSpend.Api
dotnet user-secrets set "ConnectionStrings:BlindSpend" "Host=localhost;Port=5432;Database=blindspend;Username=blindspend;Password=blindspend" --project src/BlindSpend.Api

# 3. Create the schema, then run the API
dotnet tool restore
dotnet ef database update --project src/BlindSpend.Infrastructure --connection "Host=localhost;Port=5432;Database=blindspend;Username=blindspend;Password=blindspend"
dotnet run --project src/BlindSpend.Api
```

## Status

- [x] Domain model (transactions, accounts, categories, rules, AI exchange log) with unit tests
- [x] CI pipeline
- [x] Bank provider abstraction
- [x] Fake bank provider for demos (90 days of deterministic data)
- [x] Persistence: EF Core + PostgreSQL, migrations, integration tests on a real database (Testcontainers)
- [ ] Aspire orchestration
- [ ] Bank sync with deduplication
- [ ] Categorisation chain: aggregator → MCC → user rules → ML.NET → AI (last resort)
- [ ] Privacy filter, transparency log and AI assistant
- [ ] Tink sandbox provider
- [ ] React front end
- [ ] Azure deployment
