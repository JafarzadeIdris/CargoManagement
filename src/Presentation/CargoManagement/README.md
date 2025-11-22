# ?? CargoManagement API  
**Clean Architecture · CQRS · MediatR · EF Core · JWT · MSSQL · Docker · Serilog**

CargoManagement is a modular and production-ready cargo/manifest management system built with **.NET 8**.  
It follows **Clean Architecture**, **CQRS**, and **Separation of Concerns**, ensuring scalability, maintainability, and testability.

The system supports:

- ?? **Client Authentication** (JWT Token)
- ?? **Manifest Management**
- ?? **Package Management**
- ?? **Full Docker Support**
- ?? **Unit Tests**

---

## ?? Features

### ?? Authentication  
- Generate JWT token for client applications  
- Secure endpoints using Bearer token  
- Claims-based client identification  

### ?? Manifest Management  
- Create manifest  
- Get manifest by ID  
- Paginate manifests  
- Auto-generate manifest numbers  

### ?? Package Management  
- Create package  
- Get package by ID  
- Filter + paginated package listing  
- Auto-generate tracking numbers  

### ? Technical Highlights  
- CQRS + MediatR  
- FluentValidation (global validation pipeline)  
- Domain validation using rich domain models  
- EF Core (SQL Server)  
- Repository + UnitOfWork  
- Serilog structured logging  
- AutoMapper mapping layer  
- Automatic DB migrations + seed data on startup  
- Docker Compose environment  
- Unit Tests (xUnit + FluentAssertions)

---

## ?? Architecture Overview

src/
??? CargoManagement.API ? API Layer (Controllers, Middleware, Swagger)
??? CargoManagement.Application ? CQRS, Validators, Handlers, Mapping
??? CargoManagement.Domain ? Entities, Domain Validation, Exceptions
??? CargoManagement.Infrastructure ? JWT, CurrentUserService, Serilog config
??? CargoManagement.Persistence ? DbContext, Repositories, Configurations, Seed


### ?? Layer Responsibilities

#### **Domain Layer**
- Entities: `ClientAppEntity`, `ManifestEntity`, `PackageEntity`
- Base models: `BaseEntity`, `AuditableEntity`
- Business validation via domain methods (`Set*`)
- Handles pure business logic only

#### **Application Layer**
- Commands & Queries
- MediatR handlers
- AutoMapper profiles
- FluentValidation validators
- Validation pipeline behavior
- Registers `IPasswordHasher<ClientAppEntity>`

#### **Infrastructure Layer**
- JWT token generation
- Current client extraction from JWT claims
- Serilog logging configuration

#### **Persistence Layer**
- EF Core configurations
- Repository pattern + UnitOfWork
- Query filtering helpers
- Automatic seeding (Client, Manifests, Packages)

#### **Presentation Layer (API)**
- Controllers with CQRS endpoints
- Exception middleware
- Swagger documentation
- `ApplyMigrations()` on startup

---

## ?? Technologies Used

| Category | Tool |
|---------|------|
| Framework | .NET 8 Web API |
| DB Access | EF Core (SQL Server) |
| Architecture | Clean Architecture, CQRS, MediatR |
| Validation | FluentValidation |
| Auth | JWT (HS256) |
| Logging | Serilog |
| Deployment | Docker + Docker Compose |
| Tests | xUnit, FluentAssertions |

---


## ? Requirements

- Docker  
- Docker Compose  

---

## ?? 1. Start the Application

In the project root, run:

## ?? Docker
Run with:
```bash
docker-compose up --build
```

This will:

1. Start MS SQL Server in a Docker container  
2. Start the API in another container  
3. Apply all EF Core migrations automatically  
4. Insert seed data  



## ?? Test Credentials (Seed Data)

```json
{
  "clientId": "CargoManagement",
  "clientSecret": "SuperSecretPassword123!"
}


## ?? Author
Idris Jafzarde
 .NET Developer