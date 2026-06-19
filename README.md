# CA.Test (Clean Architecture Test)

A .NET 8 solution structured following Clean Architecture principles for a timesheet management system. It demonstrates a layered architecture with Domain, Application, Infrastructure, and API projects using CQRS with MediatR, FastEndpoints, and Entity Framework Core.

## Technologies

- .NET 8
- ASP.NET Core
- FastEndpoints 5.28.0
- FastEndpoints.Swagger
- MediatR 12.4.0
- Entity Framework Core 8.0.8 (SQL Server)
- JWT Bearer Authentication
- Swagger

## Architecture

- **CA.Test.Domain** — Core domain entities (`Project`, `Task`, `Timesheet`, `User`), repository interfaces, domain errors, and shared abstractions (`Entity<TId>`, `Result<T>`, `Error`).
- **CA.Test.Application** — CQRS commands/queries, MediatR pipeline registration via `DependencyInjection`.
- **CA.Test.Infrastructure** — EF Core `TimesheetDbContext`, repository implementations, and SQL Server connection configuration.
- **CA.Test.Api** — FastEndpoints API with JWT authentication, endpoint configuration, and Swagger document generation.

## Key Features

- **Clean Architecture separation**: Strict dependency inversion — API depends on Application and Infrastructure, Application depends on Domain only.
- **CQRS pattern**: Commands and queries handled via MediatR.
- **FastEndpoints**: High-performance endpoint framework replacing traditional controllers.
- **Result pattern**: Domain operations return `Result<T>` with explicit error handling instead of exceptions.
- **Entity Framework Core**: SQL Server database with code-first configuration.
- **JWT Authentication**: Token validation with issuer, audience, and signing key verification.

## How to Run

Update the connection string in `appsettings.json`, then:

```bash
dotnet run --project src/CA.Test.Api/CA.Test.Api.csproj
```

The API will be available at `http://localhost:5185` with Swagger at `/swagger`.
