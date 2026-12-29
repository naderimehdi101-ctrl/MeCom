# MeCom API

A modular e-commerce backend built with **C#**, **ASP.NET Core Minimal APIs**, and **SQLite** using **Vertical Slice Architecture**.

## Tech Stack

- **Runtime:** .NET 11 (`net11.0`)
- **Framework:** ASP.NET Core Minimal APIs
- **Database:** Entity Framework Core 11 + SQLite
- **Validation:** FluentValidation
- **Error Handling:** FluentResults mapped to `ProblemDetails` (`ToProblemDetails()`)
- **Auth:** JWT Bearer Authentication
- **Docs:** OpenAPI / Swashbuckle (Swagger UI)
- **Caching & Protection:** Output Caching (`CachePolicies` / `CacheTags`), Rate Limiting (`RateLimitingPolicies`), and Idempotency (`IdempotencyFilter` + `IdempotencyRecord`)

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
