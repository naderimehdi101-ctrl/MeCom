# MeCom API

A modular e-commerce backend built with **C#**, **ASP.NET Core Minimal APIs**, and **SQLite** using **Vertical Slice Architecture**.

## Tech Stack

- **Runtime & Framework:** .NET 11 (`net11.0`) with **ASP.NET Core Minimal APIs** — auto-discovers endpoints via `IEndpoint` / `MapEndpoints()` and registers handlers via `AddMeComServices()`.
- **Database & ORM:** **Entity Framework Core 11** with **SQLite** — uses `IEntityTypeConfiguration<T>` classes in `Database/Configurations/` applied via `ApplyConfigurationsFromAssembly`, enum-to-string conversions, and foreign-key delete rules.
- **Validation:** **FluentValidation** — per-slice `*Validator.cs` classes reusing shared rules from `ValidationExtension.cs`.
- **Error Handling:** **FluentResults** — domain errors (`NotFoundError`, `ConflictError`, etc.) mapped cleanly to `ProblemDetails` responses via `ToProblemDetails()`.
- **Authentication & Authorization:** **JWT Bearer Authentication** — configured via `JwtOptions` (`Issuer`, `Audience`, `Key`, `ExpiryMinutes`) with role/claim checks.
- **API Documentation:** **OpenAPI / Swashbuckle** — exposes Swagger UI for inspecting and testing endpoints.
- **Caching, Rate Limiting & Idempotency:** **Output Caching** (`CachePolicies` / `CacheTags`), **Rate Limiting** (`RateLimitingPolicies`, e.g., `AuthStrict`, `ApiStandard`), and **Idempotency** (`IdempotencyFilter` + `IdempotencyRecord`) to protect write operations from retries.

## Project Structure

```text
MeCom/
├── Database/
│   ├── AppDatabase/
│   └── Configurations/
├── Extensions/
├── Features/
│   ├── Accounts/
│   │   └── Login/
│   ├── Cart/
│   │   ├── AddCart/
│   │   ├── AddCartItem/
│   │   ├── ClearCart/
│   │   ├── GetCart/
│   │   ├── GetCartByUser/
│   │   ├── RemoveCartItem/
│   │   └── UpdateCartItem/
│   ├── HealthChecks/
│   ├── Orders/
│   │   ├── CancelOrder/
│   │   ├── CreateOrder/
│   │   ├── GetOrder/
│   │   ├── GetOrdersByUser/
│   │   └── UpdateOrderStatus/
│   ├── Payments/
│   │   ├── CreatePayment/
│   │   ├── GetPayment/
│   │   ├── GetPaymentByOrder/
│   │   └── RefundPayment/
│   └── Products/
│       ├── CreateProduct/
│       ├── DeleteProduct/
│       ├── GetAllProduct/
│       ├── GetProduct/
│       └── UpdateProduct/
├── Globals/
├── Helpers/
├── Infrastructure/
├── Models/
├── Properties/
├── appsettings.json
├── appsettings.Development.json
├── MeCom.csproj
└── Program.cs
