# MyApp — Enterprise .NET 8 Template

Plantilla enterprise reutilizable basada en **Hexagonal Architecture**, **Vertical Slice**, **DDD Light**, **CQRS** y **Event-Driven Architecture**.

## Arquitectura

```
Api / WorkerHost  →  Application  →  Domain  →  SharedKernel
                         ↑
                  Infrastructure (EF, Redis, Kafka, Outbox, Inbox, JWT)
```

## Proyectos

| Proyecto | Responsabilidad |
|----------|-----------------|
| `MyApp.SharedKernel` | Result, Entity, CQRS contracts, primitivas DDD |
| `MyApp.Domain` | Entidades, Value Objects, Domain Events, Repositories (interfaces) |
| `MyApp.Application` | Commands, Queries, Handlers, Validators, Pipelines |
| `MyApp.Infrastructure` | EF Core, Redis, Kafka, Outbox, Inbox, Identity/JWT |
| `MyApp.Api` | Controllers MVC, Middleware, Swagger, Health Checks |
| `MyApp.WorkerHost` | Kafka Consumer, Outbox Processor, Inbox Processor |

## Módulos implementados

- **Orders** — CRUD completo con Outbox, Redis cache, Kafka events
- **Customers** — CRUD completo
- **Products** — CRUD completo
- **Identity** — Register, Login (JWT Bearer), GetCurrentUser

## Requisitos

- .NET 8 SDK
- Docker & Docker Compose (para infraestructura local)
- SQL Server, Redis, Kafka (vía Docker Compose)

## Documentación del sistema

| Documento | Contenido |
|-----------|-----------|
| **[docs/SISTEMA.md](docs/SISTEMA.md)** | Flujos técnicos, conexiones entre componentes, puertos y ejecución |
| **[docs/DECISIONES.md](docs/DECISIONES.md)** | Por qué se eligió cada patrón, ADRs y flujo CreateOrder con decisiones |

## Inicio rápido

### 1. Infraestructura local

```bash
docker-compose up -d sqlserver redis zookeeper kafka
```

### 2. Migraciones

```bash
dotnet ef database update --project src/MyApp.Infrastructure --startup-project src/MyApp.Api
```

### 3. Ejecutar API

```bash
dotnet run --project src/MyApp.Api
```

Swagger: `https://localhost:7xxx/swagger`

### 4. Ejecutar Worker

```bash
dotnet run --project src/MyApp.WorkerHost
```

### 5. Todo con Docker

```bash
docker-compose up --build
```

API disponible en `http://localhost:8080`

## Autenticación JWT

Usuario admin por defecto (seed automático):

| Campo | Valor |
|-------|-------|
| Email | `admin@myapp.local` |
| Password | `Admin123!` |

### Login

```http
POST /api/v1/Auth/login
Content-Type: application/json

{ "email": "admin@myapp.local", "password": "Admin123!" }
```

Usar el token en header: `Authorization: Bearer {token}`

## Endpoints principales

| Módulo | Base URL |
|--------|----------|
| Auth | `/api/v1/Auth` |
| Orders | `/api/v1/Orders` |
| Customers | `/api/v1/Customers` |
| Products | `/api/v1/Products` |
| Health | `/health` |

## Tests

```bash
# Todos los tests
dotnet test MyApp.sln

# Solo unitarios + arquitectura
dotnet test tests/MyApp.UnitTests
dotnet test tests/MyApp.ArchitectureTests
```

> Los tests de integración requieren SQL Server en ejecución (`docker-compose up sqlserver`).

## Configuración

| Sección | Descripción |
|---------|-------------|
| `ConnectionStrings:DefaultConnection` | SQL Server |
| `Redis:ConnectionString` | Redis |
| `Kafka:BootstrapServers` | Kafka brokers |
| `Jwt:Secret` | Clave JWT (cambiar en producción) |

## Patrones implementados

- Hexagonal Architecture (Ports & Adapters)
- Vertical Slice (Feature First)
- CQRS (infraestructura propia, sin MediatR)
- Repository + Unit of Work
- Result Pattern
- Outbox + Inbox Pattern
- Cache-Aside (Redis)
- Global Exception Middleware
- Correlation Id
- FluentValidation
- Serilog structured logging
- Health Checks (SQL, Redis, Kafka)

## Estructura Feature First

```
Orders/
  Commands/
    CreateOrder/
      CreateOrderCommand.cs
      CreateOrderHandler.cs
      CreateOrderValidator.cs
      CreateOrderResponse.cs
  Queries/
    GetOrder/
      ...
```

## Scripts de despliegue

```bash
# Migrar BD
bash docker/scripts/migrate.sh

# Seed (automático en startup de API)
bash docker/scripts/seed.sh
```

## Licencia

Plantilla de uso libre para proyectos enterprise.
