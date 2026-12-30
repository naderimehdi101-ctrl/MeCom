# MeCom

Modular e-commerce backend API built with .NET 11 Minimal APIs, Entity Framework Core, and SQLite using Vertical Slice Architecture.

MeCom organizes features into self-contained slices (`Accounts`, `Cart`, `Products`, `Orders`, `Payments`, `HealthChecks`) instead of monolithic service layers. Endpoints auto-register via `IEndpoint` / `MapEndpoints()`, handlers register via `AddMeComServices()`, and shared cross-cutting concerns—JWT auth, role checks, output caching, rate limiting, idempotency keys, and `ProblemDetails` error mapping—are centralized. Critical workflows combine EF Core transactions, optimistic concurrency (`Version`), and a transactional outbox with a background worker.

---

## User Instructions

1. Sign in via the login endpoint to receive a JWT bearer token.
2. Browse products (`GET /products`) and manage your cart (`Cart` endpoints).
3. Create an order (`POST /orders`), sending an `Idempotency-Key` header if your client retries requests.
4. Submit a payment (`POST /orders/{orderId}/payments`) and query order or payment status as needed.

---

## Dev Instructions

```bash
dotnet restore
dotnet build
dotnet run
```

---

## Setup & Workflow

- **Configuration:** Set JWT settings (`JwtOptions`) and database connection strings in `appsettings.Development.json` (or via user secrets / environment variables).
- **API Testing:** Inspect and test endpoints using Swagger UI in development.
- **Migrations:** Create and apply EF Core migrations whenever entities or `IEntityTypeConfiguration<T>` classes change.

## Tech Stack

| Layer | Technologies & Components |
| :--- | :--- |
| **Runtime & Framework** | .NET 11 (`net11.0`), ASP.NET Core Minimal APIs (`IEndpoint`, `MapEndpoints()`, `AddMeComServices()`) |
| **ORM & Database** | Entity Framework Core 11, SQLite (`MeComDbContext`, `IEntityTypeConfiguration<T>`) |
| **Validation** | FluentValidation (`*Validator.cs`, `GlobalValidationFilter`) |
| **Error Handling** | FluentResults (`ToProblemDetails()`), `GlobalExceptionHandler` (`DbUpdateConcurrencyException` -> `409 Conflict`) |
| **Auth & Security** | JWT Bearer authentication, role/claim checks (`JwtOptions`, `JwtSigningKeyProvider`, `RefreshToken`) |
| **API Docs** | OpenAPI / Swashbuckle (`SwaggerUI`) |
| **Resilience & Caching** | Output Caching (`CachePolicies`, `CacheTags`), Rate Limiting (`RateLimitingPolicies`), Idempotency (`GlobalIdempotencyFilter`, `IdempotencyRecord`) |
| **Background Processing** | `BackgroundService` (`OutboxProcessorWorker`) with `PeriodicTimer` and scoped `MeComDbContext` |

## Core Features

- **Accounts:** Login and JWT token issuance with refresh token support.
- **Products:** Create, read, update, delete, pricing/currency, stock tracking, and optimistic concurrency via `long Version`.
- **Cart:** Create cart, add/update/remove/clear items, and fetch by cart ID or user ID.
- **Orders:** Create order from cart inside an explicit transaction (creates order, decrements stock, clears cart), fetch order/user orders, update status, and cancel order (restores stock).
- **Payments:** Create payment, fetch by payment ID or order ID, and refund payment.
- **Transactional Outbox:** `OutboxMessage` entity, `OutboxEventTypes` string constants, polling index, and `OutboxProcessorWorker` with capped retries.
- **Health Checks:** Health monitoring endpoint.





