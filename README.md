# Product API

.NET 8 RESTful Products API using Clean Architecture, EF Core/MySQL, JWT authentication, FluentValidation, API versioning, Serilog, Swagger, Docker, and xUnit.

## Run locally
1. Start MySQL through XAMPP on port 3306 and create the `ProductDb` database.
2. Keep the connection string and JWT settings in the root `.env` file. This file is ignored by Git.
3. Run `dotnet run --project src/API`.
3. Open `/swagger` in Development mode.

## Endpoints
- `GET /api/v1/products?page=1&pageSize=20&search=phone`
- `GET /api/v1/products/{id}`
- `POST /api/v1/products` (Bearer token required): `{ "productName": "Keyboard" }`
- `PUT /api/v1/products/{id}` (Bearer token required)
- `DELETE /api/v1/products/{id}` (Bearer token required)

All errors use RFC 7807 ProblemDetails. The database schema is created on startup for assessment convenience; use EF migrations for production. The API loads database and JWT settings from `.env`; replace the generated JWT key before sharing or deploying the application.

## Test
`dotnet test ProductApi.sln`

## Architecture
Domain contains entities; Application contains DTOs, validators, and ports; Infrastructure contains EF Core and services; API contains controllers, middleware, authentication, and OpenAPI configuration.
