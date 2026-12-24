# E-Commerce Web API

A REST API for a small online store, built with ASP.NET Core 8, Entity Framework Core and SQL Server. It covers the customer side of a shop: browse the catalog, keep a basket, place an order.

## Overview

The API exposes a product catalog, a Redis-backed basket and an order flow, plus account endpoints on top of ASP.NET Core Identity and JWT. The catalog is read-only: there is no admin or back-office API yet, so products arrive through a seeder rather than through the API.

The code is split into four projects with dependencies pointing inward (API → Application and Infrastructure → Domain). It uses the patterns the project was built to practise: Repository, Unit of Work, the Specification pattern, a `Result` type instead of exceptions for expected failures, and Redis for baskets and response caching.

## What works today

| Area | What you get |
| --- | --- |
| **Catalog** | Paged product list with brand and type filters, case-insensitive name search, and sorting by name or price in either direction. Page size defaults to 5 and is capped at 10. Single product by id, plus brand and type lists. |
| **Caching** | The product list is cached in Redis for 60 seconds by a custom `RedisCache` action filter. The cache key is built from the request path and query string. |
| **Baskets** | Baskets live in Redis with a 7-day TTL. Create or replace, read, delete. |
| **Orders** | Create an order from a basket. The products are re-read from the database, the name and price are snapshotted onto the order, a delivery method is applied, and the subtotal and total are computed server-side. Then: list your orders, fetch one by id (scoped to your own email), and list delivery methods. |
| **Accounts** | Register, log in, check whether an email is registered, get the current user, and get or upsert a shipping address. JWT bearer tokens are valid for 30 minutes and carry the user's roles. |
| **Images** | Product images are served from `/Files` and returned as absolute URLs built from `UrlSettings:BaseUrl`. |
| **Startup** | Pending migrations are applied and both seeders run when the app starts, so the databases are created on first run. |
| **API docs** | Swagger UI, Development environment only. |

## Tech stack

| Layer | What is used |
| --- | --- |
| Framework | ASP.NET Core 8 Web API (`net8.0`), controller-based |
| Data access | EF Core 8 on SQL Server: code-first migrations, Fluent API configurations, owned entity types |
| Identity | ASP.NET Core Identity (`IdentityCore` with roles) and JWT bearer authentication |
| Caching and baskets | Redis through `StackExchange.Redis` |
| Mapping | AutoMapper, with custom value resolvers for image URLs |
| API docs | Swashbuckle (Swagger UI) |
| Patterns | Generic Repository, Unit of Work, Specification + evaluator, `Result`/`Error` mapped to `ProblemDetails` |

## How it is put together

```
E_Commerce.slnx
│
├── E_Commerce.API/              Web host
│   ├── Controllers/             Authentication, Baskets, Orders, Products
│   ├── Attributes/              RedisCacheAttribute (response caching filter)
│   ├── Extentions/              Service registration, migrate and seed on startup
│   └── Files/images/products/   Product images served at /Files
│
├── E_Commerce.Application/      Use cases
│   ├── Common/                  Result, Error, PaginatedResult, query params
│   ├── Contracts/               Service interfaces
│   ├── DTOs/                    Request and response models (DataAnnotations)
│   ├── Profiles/                AutoMapper profiles
│   ├── Resolvers/               Image URL resolvers and UrlSetting
│   ├── Services/                Product, Basket, Order, Authentication, Cache
│   └── Spacifications/          Specifications for products and orders
│
├── E_Commerce.Domain/           Entities and the contracts the outer layers implement
│   ├── Entities/                Product, ProductBrand, ProductType, Order, ...
│   └── Contracts/               IGenericRepository, IUnitOfWork, ISpecifications
│
└── E_Commerce.Infrastructure/   Implementations and persistence
    ├── Data/                    ECommerceDbContext, configurations, migrations
    ├── Identity/                StoreIdentityDbContext, ApplicationUser, JWT
    ├── Repositories/            GenericRepository, UnitOfWork, BasketRepository
    ├── Spacifications/          SpecificationEvaluator (spec to IQueryable)
    └── DataSeeding/             Catalog and identity seeders
```

**A request.** A controller receives the call and delegates to an Application service. The service asks the Unit of Work for a repository and passes it a specification; the evaluator turns that specification into an `IQueryable` with the filters, includes, ordering and paging. The service returns a `Result<T>`, and `ApiBaseController` converts it into either the value or a `ProblemDetails` response.

**Two databases.** `ECommerceDbContext` holds the catalog and orders (`Products`, `ProductBrands`, `ProductTypes`, `Orders`, `OrderItems`, `DeliveryMethods`). `StoreIdentityDbContext` holds Identity (`Users`, `Roles`, `UserRoles`, `Addresses` and the standard Identity tables). Each has its own migration folder.

**Errors.** A failed `Result` carries one or more `Error` records with a type, and the base controller maps the type to a status code: 400 for validation, 401 for unauthorized or bad credentials, 403 for forbidden, 404 for not found, 409 for conflict, 500 otherwise.

## Run it locally

### Prerequisites

- .NET 8 SDK
- SQL Server (LocalDB, Express or a full instance)
- Redis, or Memurai on Windows, or `docker run -p 6379:6379 redis`

### 1. Set the connection strings

`E_Commerce.API/appsettings.json` ships with these defaults:

| Key | Default value |
| --- | --- |
| `ConnectionStrings:DefaultConnection` | `Server = .;Database=ECommerceDb;Trusted_Connection = true;TrustServerCertificate = true;` |
| `ConnectionStrings:IdentityConnection` | `Server = .;Database=ECommerceIdentityDb;Trusted_Connection = true;TrustServerCertificate = true;` |
| `ConnectionStrings:RedisConnection` | `localhost` |

Point `DefaultConnection` at the catalog database, `IdentityConnection` at the identity database and `RedisConnection` at Redis. SQL authentication works too:

```
Server=localhost;Database=ECommerceDb;User Id=sa;Password=<your-password>;TrustServerCertificate=true
```

### 2. Restore and run

```bash
git clone https://github.com/Mo-Ahmed-Ah/ASP.NET-E_Commerce-.git
cd ASP.NET-E_Commerce-
dotnet restore
dotnet run --project E_Commerce.API
```

Migrations and seeding run at startup, so the first launch creates both databases. Swagger opens at `https://localhost:7023/swagger` in Development; the `http` profile listens on `http://localhost:5284`.

### 3. Migrations, by hand

```bash
dotnet ef database update --context ECommerceDbContext \
  --project E_Commerce.Infrastructure --startup-project E_Commerce.API

dotnet ef database update --context StoreIdentityDbContext \
  --project E_Commerce.Infrastructure --startup-project E_Commerce.API
```

To add a migration after changing an entity:

```bash
dotnet ef migrations add <Name> --context ECommerceDbContext \
  --project E_Commerce.Infrastructure --startup-project E_Commerce.API \
  --output-dir Data/Migrations
```

### 4. Seed data

The identity seeder creates the `Admin` and `SuperAdmin` roles and one super-admin account on an empty database.

The catalog seeder reads `brands.json`, `types.json`, `products.json` and `delivery.json` from a `DataSeed` folder beside the built API assembly (`AppContext.BaseDirectory/DataSeed`), and skips any table that already has rows. **Those files are not in this repository yet**, so a fresh database starts with an empty catalog and the product endpoints return 404. Committing them is the first item under "What is next".

## API endpoints

Routes are relative to the API root. `Bearer` means the request needs `Authorization: Bearer <token>` from `/api/Authentication/login`.

| Method | Route | Auth | Purpose |
| --- | --- | --- | --- |
| POST | `/api/Authentication/register` | Anonymous | Create an account and return a JWT |
| POST | `/api/Authentication/login` | Anonymous | Sign in and return a JWT |
| GET | `/api/Authentication/emailexists?email=` | Anonymous | Check whether an email is already registered |
| GET | `/api/Authentication/currentuser` | Bearer | Profile of the signed-in user, with a fresh token |
| GET | `/api/Authentication/address` | Bearer | The signed-in user's shipping address |
| PUT | `/api/Authentication/address` | Bearer | Create or update that address |
| GET | `/api/Products` | Bearer | Paged catalog: `brandId`, `typeId`, `searchValue`, `sort`, `pageIndex`, `pageSize`. Cached for 60s |
| GET | `/api/Products/{id}` | Bearer | One product with its brand and type |
| GET | `/api/Products/Types` | Bearer | All product types |
| GET | `/api/Products/Brands` | Bearer | All product brands |
| GET | `/api/Baskets/{id}` | Bearer | Read a basket |
| POST | `/api/Baskets` | Bearer | Create or replace a basket |
| DELETE | `/api/Baskets/{id}` | Bearer | Delete a basket |
| POST | `/api/Orders` | Bearer | Create an order from a basket |
| GET | `/api/Orders` | Bearer | The signed-in user's orders |
| GET | `/api/Orders/{id}` | Bearer | One order, limited to the signed-in user's own |
| GET | `/api/Orders/DeliveryMethod` | Anonymous | Available delivery methods |
| GET | `/WeatherForecast` | Anonymous | Template sample left over from `dotnet new`; not part of the domain |

`sort` accepts `None`, `NameAsc`, `NameDesc`, `PriceAsc` or `PriceDesc`.

Because every catalog endpoint requires a token, testing in Swagger means registering or logging in first and pasting the token into **Authorize**.

## Configuration

| Key | Meaning |
| --- | --- |
| `ConnectionStrings:DefaultConnection` | Catalog and orders database |
| `ConnectionStrings:IdentityConnection` | Identity database |
| `ConnectionStrings:RedisConnection` | Redis endpoint for baskets and caching |
| `UrlSettings:BaseUrl` | Base URL used to build absolute product image URLs |
| `Jwt:SecretKey` | HMAC-SHA256 signing key, at least 32 characters |
| `Jwt:Issure` / `Jwt:Audionce` | JWT issuer and audience. The names are misspelled in the code and the config; they have to match |
| `Jwt:ExpirationMinutes` | Token lifetime, currently 30 minutes |

Redis is needed for the product listing and baskets. The `IConnectionMultiplexer` is a singleton that connects on first use, so without Redis those endpoints fail while the rest of the app still starts.

## What is next

- Commit the catalog seed JSON files and copy them to the build output, so a fresh clone comes up with data.
- Add catalog management endpoints (create and update products, brands, types), so the catalog is not read-only.
- Turn on API versioning. The packages and `ApiVersioningSettings()` exist, but the call and the `[ApiVersion]` attribute are commented out, and the controllers are not in a `v1` folder yet.
- Move the JWT signing key and the seeded super-admin credentials out of `appsettings.json` and the seeder into user secrets or environment variables, and rotate the key that is committed now.
- Add refresh tokens, and role-based authorization for the future admin endpoints.
- Add stock tracking and order status transitions. Nothing moves an order past its initial status, and there is no payment provider integration.
- Remove the `WeatherForecast` controller and model.
- Add tests: unit tests for the services and specifications, integration tests for the endpoints.
- Add a global exception handler and request logging.
- Add Docker Compose with SQL Server and Redis for a one-command setup.
