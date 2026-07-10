# MyApp — Cómo interactúa el sistema

Documentación de la arquitectura, conexiones entre componentes y flujos de ejecución de la plantilla enterprise MyApp (.NET 8).

> Ver también **[DECISIONES.md](DECISIONES.md)** — por qué se eligió cada patrón y ADRs.

---

## Índice

1. [Visión general](#1-visión-general)
2. [Contenedores y conexiones](#2-contenedores-y-conexiones)
3. [Capas y dependencias](#3-capas-y-dependencias)
4. [Flujo HTTP](#4-flujo-http)
5. [Flujo CQRS](#5-flujo-cqrs)
6. [Flujo Redis](#6-flujo-redis)
7. [Flujo Kafka, Outbox e Inbox](#7-flujo-kafka-outbox-e-inbox)
8. [Flujo WorkerHost](#8-flujo-workerhost)
9. [Flujo Unit of Work](#9-flujo-unit-of-work)
10. [Flujo Result Pattern](#10-flujo-result-pattern)
11. [Flujo JWT / Identity](#11-flujo-jwt--identity)
12. [Módulos de negocio](#12-módulos-de-negocio)
13. [Configuración y puertos](#13-configuración-y-puertos)
14. [Cómo ejecutar](#14-cómo-ejecutar)

---

## 1. Visión general

MyApp es un **monolito modular** con arquitectura hexagonal. Dos procesos ejecutables comparten la misma lógica de negocio:

| Proceso | Rol | Entrada |
|---------|-----|---------|
| **MyApp.Api** | Adaptador HTTP | Requests REST |
| **MyApp.WorkerHost** | Adaptador asíncrono | Kafka + timers (Outbox/Inbox) |

Ambos consumen **MyApp.Application** (casos de uso) e **MyApp.Infrastructure** (persistencia, caché, mensajería).

```
                    ┌─────────────────────────────────────────┐
                    │           ADAPTADORES DE ENTRADA         │
                    │  MyApp.Api          MyApp.WorkerHost     │
                    └──────────────┬──────────────────────────┘
                                   │
                    ┌──────────────▼──────────────────────────┐
                    │         MyApp.Application                  │
                    │  Commands / Queries / Handlers / Pipes    │
                    └──────────────┬──────────────────────────┘
                                   │
          ┌────────────────────────┼────────────────────────┐
          │                        │                        │
┌─────────▼─────────┐   ┌─────────▼─────────┐   ┌─────────▼─────────┐
│   MyApp.Domain    │   │ MyApp.SharedKernel │   │  Puertos (interfaces)│
│  Entidades, VOs   │   │ Result, CQRS       │   │  ICacheService, etc. │
└───────────────────┘   └────────────────────┘   └───────────────────┘
                                   │
                    ┌──────────────▼──────────────────────────┐
                    │       MyApp.Infrastructure               │
                    │  EF Core, Redis, Kafka, Outbox, Inbox   │
                    └─────────────────────────────────────────┘
```

---

## 2. Contenedores y conexiones

```mermaid
flowchart LR
    Client[Cliente / Browser]
    Api[MyApp.Api]
    Worker[MyApp.WorkerHost]
    SQL[(SQL Server :1433)]
    Redis[(Redis :6379)]
    Kafka[Kafka :9092]

    Client -->|HTTP REST + JWT| Api
    Api --> Application
    Worker --> Application
    Application --> Infrastructure
    Infrastructure --> SQL
    Infrastructure --> Redis
    Infrastructure --> Kafka
    Worker -->|Consume / Produce| Kafka
    Api -.->|escribe Outbox| SQL
    Worker -.->|lee Outbox / escribe Inbox| SQL
```

### Tabla de conexiones

| Componente | Puerto | Conecta con | Propósito |
|------------|--------|-------------|-----------|
| MyApp.Api | 5010 / 7287 (dev), 8080 (Docker) | Application, Infrastructure | REST, Swagger, Health |
| MyApp.WorkerHost | — | Application, Infrastructure | Outbox, Inbox, Kafka Consumer |
| SQL Server | 1433 | EF Core `AppDbContext` | Datos, Outbox, Inbox, Identity |
| Redis | 6379 | `RedisCacheService` | Caché de lecturas |
| Kafka | 9092 | Producer / Consumer | Eventos de dominio |
| Zookeeper | 2181 | Kafka | Coordinación de brokers |

### Topics Kafka

| Topic | Eventos |
|-------|---------|
| `myapp.orders.events` | OrderCreated, OrderUpdated, OrderDeleted |
| `myapp.customers.events` | CustomerCreated, CustomerUpdated, CustomerDeleted |
| `myapp.products.events` | ProductCreated, ProductUpdated, ProductDeleted |

---

## 3. Capas y dependencias

```
MyApp.Api / WorkerHost
        │
        ▼
MyApp.Infrastructure  ──implementa──▶  interfaces de Application
        │
        ▼
MyApp.Application   ──orquesta──▶   MyApp.Domain
        │
        ▼
MyApp.Domain        ──usa──▶        MyApp.SharedKernel
```

### Reglas de dependencia

| Permitido | Prohibido |
|-----------|-----------|
| Api → Application, Infrastructure | Domain → Infrastructure |
| Application → Domain, SharedKernel | Application → Infrastructure |
| Infrastructure → Application, Domain | Api → Domain (directo) |
| Domain → SharedKernel | SharedKernel → cualquier otro proyecto |

### Organización Feature First

Cada módulo (Orders, Customers, Products, Identity) sigue la misma estructura:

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
      GetOrderQuery.cs
      GetOrderHandler.cs
      GetOrderResponse.cs
```

No existen carpetas globales `Handlers/`, `Validators/` ni `DTOs/`.

---

## 4. Flujo HTTP

Desde que el cliente envía un request hasta que recibe la respuesta HTTP.

```
 Cliente
    │
    │  POST /api/v1/Orders  +  Authorization: Bearer {token}
    ▼
┌───────────────────────────────────────────────────────────────┐
│ CorrelationIdMiddleware     →  X-Correlation-Id en header/log  │
└───────────────────────────────┬───────────────────────────────┘
                                ▼
┌───────────────────────────────────────────────────────────────┐
│ RequestLoggingMiddleware    →  Serilog estructurado            │
└───────────────────────────────┬───────────────────────────────┘
                                ▼
┌───────────────────────────────────────────────────────────────┐
│ JwtBearer Middleware        →  valida token (excepto Auth)      │
└───────────────────────────────┬───────────────────────────────┘
                                ▼
┌───────────────────────────────────────────────────────────────┐
│ OrdersController              →  CommandDispatcher.DispatchAsync│
└───────────────────────────────┬───────────────────────────────┘
                                ▼
┌───────────────────────────────────────────────────────────────┐
│ ResultExtensions.ToActionResult → 201 / 400 / 404 / 409         │
└───────────────────────────────────────────────────────────────┘

 (excepción no controlada)
                                ▼
┌───────────────────────────────────────────────────────────────┐
│ GlobalExceptionMiddleware     →  ProblemDetails + CorrelationId  │
└───────────────────────────────────────────────────────────────┘
```

**Punto de entrada:** `Program.cs` solo orquesta. La configuración vive en:

- `WebApplicationBuilderExtensions.AddApi()` — servicios
- `WebApplicationExtensions.UseApi()` — pipeline HTTP
- `DatabaseSeeder.SeedAsync()` — migraciones y seed

---

## 5. Flujo CQRS

CQRS propio (sin MediatR). Commands y Queries usan dispatchers y pipelines independientes.

### Command (escritura)

```
 Controller
    │
    ▼
 ICommandDispatcher
    │
    ▼
 CommandPipeline
    │
    ├──▶ LoggingBehavior
    ├──▶ ValidationBehavior      (FluentValidation → Result.Failure)
    ├──▶ TransactionBehavior     (IUnitOfWork: BEGIN → handler → COMMIT)
    └──▶ Handler
              │
              ├── Dominio (Aggregate)
              ├── IRepository
              ├── IOutboxWriter    (eventos → tabla Outbox)
              └── ICacheService    (invalidación)
    │
    ▼
 Result<TResponse>
```

### Query (lectura)

```
 Controller
    │
    ▼
 IQueryDispatcher
    │
    ▼
 QueryPipeline
    │
    ├──▶ LoggingBehavior
    ├──▶ ValidationBehavior
    ├──▶ CachingBehavior         (solo si ICacheableQuery)
    └──▶ Handler
              │
              ├── IRepository (AsNoTracking)
              └── mapeo manual → Response
    │
    ▼
 Result<TResponse>
```

| Aspecto | Command | Query |
|---------|---------|-------|
| Transacción | Sí (`TransactionBehavior`) | No |
| Caché | Invalidación | Lectura (opt-in) |
| Outbox | Sí | No |
| Pipeline behaviors | Logging, Validation, Transaction | Logging, Validation, Caching |

---

## 6. Flujo Redis

Estrategia **Cache-Aside**. Solo queries que implementan `ICacheableQuery` usan caché.

```
 GetOrderQuery  (ICacheableQuery)
    │
    ▼
 CachingBehavior
    │
    ├── GET  order:{id}  en Redis
    │       ├── HIT  → Result.Success(cached)   [fin]
    │       └── MISS → continúa
    ▼
 GetOrderHandler → SQL Server
    │
    ▼
 SET  order:{id}  TTL = 5 min
    │
    ▼
 Result<GetOrderResponse>
```

### Invalidación (Commands)

Cuando un Command modifica datos, el handler invalida las claves afectadas:

```
CreateOrderHandler / UpdateOrderHandler / DeleteOrderHandler
    │
    ├── RemoveAsync("order:{id}")
    └── RemoveByPrefixAsync("orders:list:")
```

### Claves de caché

Definidas en `SharedKernel/Constants/CacheKeys.cs`:

| Clave | Uso |
|-------|-----|
| `order:{id}` | Detalle de orden |
| `orders:list:{page}:{size}` | Listado paginado |
| `customer:{id}` | Detalle de cliente |
| `customers:list:{page}:{size}` | Listado clientes |
| `product:{id}` | Detalle de producto |
| `products:list:{page}:{size}` | Listado productos |

---

## 7. Flujo Kafka, Outbox e Inbox

Garantiza **consistencia transaccional** al publicar eventos y **idempotencia** al consumirlos.

### Fase 1 — Escritura (API, misma transacción SQL)

```
 CreateOrderHandler
    │
    ├── INSERT Order          ─┐
    ├── INSERT OutboxMessage   │  misma transacción EF
    │     Status: Pending      │
    └── UnitOfWork.Commit()   ─┘
```

Si Kafka fallara en este momento, el evento **no se pierde**: queda en Outbox.

### Fase 2 — Outbox Processor (WorkerHost, cada ~5 s)

```
 OutboxProcessorHostedService
    │
    ├── SELECT OutboxMessages WHERE Status = Pending
    ├── KafkaProducer.Publish(topic, envelope)
    └── UPDATE Status = Published
```

### Fase 3 — Kafka Consumer (WorkerHost)

```
 KafkaConsumerHostedService
    │
    ├── Consume(topic)
    └── InboxWriter.Write(messageId, eventType, payload)
              │
              └── INSERT InboxMessage  Status: Received
```

### Fase 4 — Inbox Processor (WorkerHost, cada ~5 s)

```
 InboxProcessorHostedService
    │
    ├── SELECT InboxMessages WHERE Status = Received
    ├── Verificar MessageId único (skip si ya procesado)
    ├── Procesar según EventType
    └── UPDATE Status = Processed
```

### Diagrama completo

```
┌─────────┐   misma TX    ┌─────────┐
│  Order  │◄─────────────►│ Outbox  │
└─────────┘               └────┬────┘
                               │ OutboxProcessor
                               ▼
                          ┌─────────┐
                          │  Kafka  │
                          └────┬────┘
                               │ Consumer
                               ▼
                          ┌─────────┐
                          │  Inbox  │
                          └────┬────┘
                               │ InboxProcessor
                               ▼
                          Handler interno
```

### Correlation Id en mensajería

El `X-Correlation-Id` del request HTTP se propaga:

```
HTTP Header → OutboxMessage.CorrelationId → Kafka Header → InboxMessage → Logs
```

---

## 8. Flujo WorkerHost

Proceso separado de la API. Ejecuta tres `BackgroundService`:

| HostedService | Intervalo | Responsabilidad |
|---------------|-----------|-----------------|
| `KafkaConsumerHostedService` | Continuo | Kafka → Inbox |
| `OutboxProcessorHostedService` | ~5 s | Outbox → Kafka |
| `InboxProcessorHostedService` | ~5 s | Inbox → procesamiento |

```
 WorkerHost Program.cs
    │
    ├── AddWorkerHost()
    │     ├── Serilog
    │     ├── AddApplication()
    │     ├── AddInfrastructure()
    │     └── 3 × IHostedService
    │
    └── Run()

 Cada iteración de processor:
    ├── IServiceScopeFactory.CreateScope()   ← scoped services (DbContext)
    ├── Procesar batch (20 mensajes)
    └── CancellationToken para graceful shutdown
```

**Por qué separar API y Worker:** escalar consumidores de Kafka sin aumentar réplicas de la API.

---

## 9. Flujo Unit of Work

Solo aplica a **Commands** vía `TransactionBehavior`.

```
 TransactionBehavior
    │
    ▼
 BeginTransactionAsync()
    │
    ▼
 Handler
    ├── Repository.Add/Update/Remove  (tracked por DbContext)
    ├── OutboxWriter.WriteAsync
    └── Domain events collected
    │
    ▼
 SaveChangesAsync()        →  EF persiste todo en una TX
    │
    ▼
 CommitTransactionAsync()
    │
    └── (excepción → RollbackTransactionAsync)
```

| Responsabilidad | Repository | UnitOfWork |
|-----------------|------------|------------|
| Consultas del aggregate | ✅ | ❌ |
| Add / Update / Remove | ✅ | ❌ |
| Coordinar transacción | ❌ | ✅ |
| SaveChanges / Commit | ❌ | ✅ |

---

## 10. Flujo Result Pattern

Errores esperados son **valores**, no excepciones.

```
 Handler
    │
    ├── Éxito:     return Result<T>.Success(data)
    ├── Negocio:   return Result<T>.Failure(Error.NotFound(...))
    └── Inesperado: excepción → GlobalExceptionMiddleware

 Controller
    │
    ▼
 result.ToActionResult()
    │
    ├── Success → 200 OK / 201 Created
    └── Failure → mapeo por ErrorType
```

| ErrorType | HTTP |
|-----------|------|
| Validation | 400 Bad Request |
| NotFound | 404 Not Found |
| Conflict | 409 Conflict |
| Unauthorized | 401 Unauthorized |
| Forbidden | 403 Forbidden |
| Unexpected | 500 Internal Server Error |

---

## 11. Flujo JWT / Identity

### Registro

```
 POST /api/v1/Auth/register
    → RegisterUserHandler
    → IAuthenticationService.RegisterAsync
    → UserManager.CreateAsync + rol "User"
    → JwtTokenService.GenerateToken
    → { userId, email, token }
```

### Login

```
 POST /api/v1/Auth/login
    → LoginHandler
    → IAuthenticationService.LoginAsync
    → SignInManager.CheckPasswordSignInAsync
    → JwtTokenService.GenerateToken
    → { userId, email, token }
```

### Request protegido

```
 Header: Authorization: Bearer {token}
    → JwtBearer valida Issuer / Audience / Secret
    → [Authorize] en Controllers
    → ICurrentUserService.UserId disponible en handlers
```

### Usuario admin (seed automático)

| Campo | Valor |
|-------|-------|
| Email | `admin@myapp.local` |
| Password | `Admin123!` |
| Rol | Admin |

Controllers `Orders`, `Customers`, `Products` requieren JWT. `Auth/register` y `Auth/login` son `[AllowAnonymous]`.

---

## 12. Módulos de negocio

Todos siguen la misma arquitectura vertical slice.

### Orders

| Tipo | Casos de uso |
|------|--------------|
| Commands | CreateOrder, UpdateOrder, DeleteOrder |
| Queries | GetOrder (cached), GetOrders (cached) |

Interacciones: reduce stock de Product, valida Customer, escribe Outbox, invalida Redis.

### Customers

| Tipo | Casos de uso |
|------|--------------|
| Commands | CreateCustomer, UpdateCustomer, DeleteCustomer |
| Queries | GetCustomer (cached), GetCustomers (cached) |

### Products

| Tipo | Casos de uso |
|------|--------------|
| Commands | CreateProduct, UpdateProduct, DeleteProduct |
| Queries | GetProduct (cached), GetProducts (cached) |

### Identity

| Tipo | Casos de uso |
|------|--------------|
| Commands | RegisterUser, Login |
| Queries | GetCurrentUser |

---

## 13. Configuración y puertos

Archivo principal: `src/MyApp.Api/appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=MyAppDb;..."
  },
  "Redis": { "ConnectionString": "localhost:6379" },
  "Kafka": { "BootstrapServers": "localhost:9092" },
  "Jwt": { "Issuer": "MyApp", "Audience": "MyApp.Api", "Secret": "..." }
}
```

### Endpoints API (desarrollo)

| Recurso | URL |
|---------|-----|
| Swagger | `https://localhost:7287/swagger` |
| Health | `http://localhost:5010/health` |
| Auth login | `POST /api/v1/Auth/login` |
| Orders | `/api/v1/Orders` |
| Customers | `/api/v1/Customers` |
| Products | `/api/v1/Products` |

---

## 14. Cómo ejecutar

### Desarrollo local

```bash
# 1. Infraestructura
docker-compose up -d sqlserver redis zookeeper kafka

# 2. Migraciones (automáticas al iniciar API, o manual):
dotnet ef database update --project src/MyApp.Infrastructure --startup-project src/MyApp.Api

# 3. API
dotnet run --project src/MyApp.Api

# 4. Worker (terminal separado)
dotnet run --project src/MyApp.WorkerHost
```

### Todo con Docker

```bash
docker-compose up --build
# API → http://localhost:8080
```

### Tests

```bash
dotnet test MyApp.sln
```

---

## Referencia rápida: un CreateOrder de punta a punta

```
1. Cliente POST /api/v1/Orders + JWT
2. Middleware (CorrelationId, Logging, JWT)
3. OrdersController → CreateOrderCommand
4. CommandPipeline (Log → Validate → Transaction)
5. CreateOrderHandler:
   - Valida Customer y Products
   - Order.Create + AddItem + Confirm
   - Reduce stock
   - OutboxWriter (domain events)
   - Invalida Redis
6. UnitOfWork.Commit → SQL (Order + Outbox en misma TX)
7. Result → 201 Created

--- asíncrono (WorkerHost) ---

8. OutboxProcessor → Kafka (myapp.orders.events)
9. KafkaConsumer → InboxMessage
10. InboxProcessor → Processed
```

---

*Documento generado para la plantilla MyApp Enterprise. Ver también [README.md](../README.md) para inicio rápido.*
