# MeCom API

A modular e-commerce backend built with **C#**, **ASP.NET Core Minimal APIs**, and **SQLite** using **Vertical Slice Architecture**.

## Tech Stack

- **Runtime:** .NET 11 (`net11.0`)
- **Framework:** ASP.NET Core Minimal APIs
- **Database:** Entity Framework Core 11 + SQLite (`MeCom.db`)
- **Validation:** FluentValidation
- **Error Handling:** FluentResults mapped to `ProblemDetails` (`ToProblemDetails()`)
- **Auth:** JWT Bearer Authentication
- **Docs:** OpenAPI / Swashbuckle (Swagger UI)
- **Caching & Protection:** Output Caching (`CachePolicies` / `CacheTags`), Rate Limiting (`RateLimitingPolicies`), and Idempotency (`IdempotencyFilter` + `IdempotencyRecord`)

## Architecture

Each feature lives in its own vertical slice under `MeCom/Features/<Feature>/<Action>`:

- `*Endpoint.cs` — implements `IEndpoint` (auto-discovered via `MapEndpoints()`)
- `*Handler.cs` — contains request/response DTOs and business logic (auto-registered as scoped via `AddMeComServices()`)
- `*Validator.cs` — FluentValidation rules using shared extensions from `ValidationExtension.cs`

Database entities are configured separately via `IEntityTypeConfiguration<T>` and loaded automatically in `MeComDbContext.OnModelCreating` using `ApplyConfigurationsFromAssembly`.

## Project Structure

```text
MeCom/
├── Database/
│   ├── Configurations/     # EF Core IEntityTypeConfiguration<T> classes
│   └── MeComDbContext.cs
├── Extensions/             # IEndpoint, MeComEndpoints, MeComServices, ValidationExtension
├── Features/
│   ├── Accounts/
│   ├── Cart/
│   ├── HealthChecks/
│   ├── Orders/
│   ├── Payments/
│   │   ├── CreatePayment/
│   │   ├── GetPayment/
│   │   ├── GetPaymentsByOrder/
│   │   └── RefundPayment/
│   └── Products/
├── Models/                 # Product, Cart, Order, Payment, User, IdempotencyRecord, JwtOptions
└── Program.cs
