# MyApp — Decisiones arquitectónicas

Registro de las decisiones de diseño de la plantilla enterprise MyApp (.NET 8), con el razonamiento detrás de cada elección, las alternativas descartadas y los trade-offs aceptados.

> **Documentos relacionados**
> - [SISTEMA.md](SISTEMA.md) — Flujos técnicos y cómo interactúan los componentes
> - [README.md](../README.md) — Inicio rápido y configuración

---

## Índice

1. [Principios rectores](#1-principios-rectores)
2. [Árbol de decisiones](#2-árbol-de-decisiones)
3. [Decisiones detalladas](#3-decisiones-detalladas)
4. [ADRs](#4-adrs-architecture-decision-records)
5. [Flujo CreateOrder con decisiones](#5-flujo-createorder-con-decisiones)
6. [Cómo extender la plantilla](#6-cómo-extender-la-plantilla)

---

## 1. Principios rectores

Todas las decisiones siguen estos tres pilares:

| Principio | Qué implica en la práctica |
|-----------|----------------------------|
| **Simplicidad** | KISS y DRY sin sobreingeniería. Sin MediatR, AutoMapper ni MassTransit cuando un patrón propio transparente es suficiente. |
| **Testabilidad** | Puertos como interfaces, `Result` en lugar de excepciones de negocio, `ArchitectureTests` con NetArchTest en CI. |
| **Observabilidad** | `CorrelationId` de HTTP a Kafka, Serilog estructurado, Health Checks en SQL / Redis / Kafka. |

Objetivos explícitos del diseño: bajo acoplamiento, alta cohesión, SOLID, separación de responsabilidades, mantenibilidad a largo plazo y **evitar sobreingeniería**.

---

## 2. Árbol de decisiones

El orden refleja el diseño de la Fase 1: primero la estructura, luego los patrones transversales.

```mermaid
flowchart TD
    A[Plantilla Enterprise .NET 8] -->|Monolito modular| B[Hexagonal]
    B -->|Ports & Adapters| C[Vertical Slice]
    C -->|Feature First| D[CQRS propio]
    D -->|Sin MediatR| E[DDD Light]
    E -->|Entidades + VOs| F[JWT Bearer]
    F -->|ASP.NET Identity| G[Outbox + Inbox + Kafka]
    G -->|Consistencia TX| H[Api + WorkerHost]
    H -->|Escalado independiente| I[Redis Cache-Aside]
    I -->|Opt-in| J[Result Pattern]
    J -->|Errores como valores| K[Tipos explícitos + Program.cs mínimo]
```

---

## 3. Decisiones detalladas

### 3.1 Monolito modular

| | |
|---|---|
| **Decisión** | Monolito modular con fronteras claras entre capas |
| **Por qué** | Un solo despliegue con separación lógica. Escala horizontal por proceso (Api vs Worker) sin la complejidad operativa de microservicios desde el día uno. |
| **Descartado** | Microservicios desde inicio · Monolito sin capas |
| **Trade-off** | Menos autonomía de despliegue por módulo; compensado con Vertical Slice y posible extracción futura vía eventos Kafka. |

---

### 3.2 Hexagonal (Ports & Adapters)

| | |
|---|---|
| **Decisión** | Arquitectura hexagonal como estructura de dependencias |
| **Por qué** | Las dependencias apuntan hacia el dominio. `Infrastructure` implementa interfaces de `Application` / `Domain`. Facilita tests con mocks y sustituir EF, Redis o Kafka sin tocar casos de uso. |
| **Descartado** | Clean Architecture con muchas capas · N-Tier clásico |
| **Trade-off** | Más proyectos y disciplina en referencias; evita el *Big Ball of Mud* a largo plazo. |

**Reglas de dependencia:**

| Permitido | Prohibido |
|-----------|-----------|
| Api / WorkerHost → Application, Infrastructure | Domain → Infrastructure |
| Application → Domain, SharedKernel | Application → Infrastructure |
| Infrastructure → Application, Domain | Api → Domain (directo) |
| Domain → SharedKernel | SharedKernel → cualquier otro proyecto |

---

### 3.3 Vertical Slice + Feature First

| | |
|---|---|
| **Decisión** | Organizar por caso de uso, no por tipo técnico |
| **Por qué** | Todo lo de `CreateOrder` vive junto: Command, Handler, Validator, Response. Alta cohesión; un desarrollador toca un solo lugar para una feature. |
| **Descartado** | Carpetas globales `Handlers/`, `DTOs/`, `Validators/` |
| **Trade-off** | Puede haber duplicación menor entre slices; se acepta a cambio de navegabilidad y ownership claro. |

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

---

### 3.4 CQRS propio (sin MediatR)

| | |
|---|---|
| **Decisión** | Dispatchers y pipelines propios con behaviors explícitos |
| **Por qué** | Control total del orden: `Log → Validate → Transaction` (commands) o `Log → Validate → Cache` (queries). Sin reflexión ni convenciones mágicas. Menos dependencias. |
| **Descartado** | MediatR · Minimal APIs sin capa Application |
| **Trade-off** | Más boilerplate de registro DI; compensado con patrones repetibles por módulo. |

| Aspecto | Command | Query |
|---------|---------|-------|
| Transacción | Sí (`TransactionBehavior`) | No |
| Caché | Invalidación | Lectura opt-in (`ICacheableQuery`) |
| Outbox | Sí | No |
| Behaviors | Logging, Validation, Transaction | Logging, Validation, Caching |

---

### 3.5 DDD Light

| | |
|---|---|
| **Decisión** | Modelado táctico sin Event Sourcing ni bounded contexts separados |
| **Por qué** | Entidades con factory methods, Value Objects (`Email`, `Money`), Domain Events y repositorios como interfaces. Suficiente para CRUD enterprise con reglas de negocio. |
| **Descartado** | DDD completo con Bounded Contexts · Modelo anémico sin VOs |
| **Trade-off** | No modela todos los patrones de Evans; cubre el 80% de casos reales. |

---

### 3.6 JWT Bearer + ASP.NET Identity

| | |
|---|---|
| **Decisión** | Autenticación stateless con JWT en header `Authorization: Bearer` |
| **Por qué** | API compatible con SPAs y móviles. Identity gestiona usuarios, roles y hash de contraseñas sin reinventar seguridad. |
| **Descartado** | Cookies de sesión · OAuth externo obligatorio |
| **Trade-off** | Revocación de tokens requiere estrategia adicional (blacklist / refresh tokens). |

Usuario admin por defecto (seed): `admin@myapp.local` / `Admin123!`

---

### 3.7 Outbox + Inbox + Kafka

| | |
|---|---|
| **Decisión** | Patrón Outbox/Inbox con Kafka como bus de eventos |
| **Por qué** | Outbox garantiza que el evento no se pierde si Kafka cae (misma transacción SQL que el aggregate). Inbox evita procesar el mismo mensaje dos veces (idempotencia). |
| **Descartado** | Publicar directo a Kafka desde el handler · RabbitMQ · Sin mensajería |
| **Trade-off** | Latencia eventual (~5 s en processors); consistencia fuerte en escritura, eventual en propagación. |

```mermaid
flowchart LR
    Order[(Order)] <-->|misma TX| Outbox[(Outbox)]
    Outbox -->|OutboxProcessor| Kafka[Kafka]
    Kafka -->|Consumer| Inbox[(Inbox)]
    Inbox -->|InboxProcessor| Handler[Handler interno]
```

**Topics por módulo:**

| Topic | Eventos |
|-------|---------|
| `myapp.orders.events` | OrderCreated, OrderUpdated, OrderDeleted |
| `myapp.customers.events` | CustomerCreated, CustomerUpdated, CustomerDeleted |
| `myapp.products.events` | ProductCreated, ProductUpdated, ProductDeleted |

---

### 3.8 Api + WorkerHost separados

| | |
|---|---|
| **Decisión** | Dos procesos ejecutables que comparten Application e Infrastructure |
| **Por qué** | Escalar consumidores Kafka sin duplicar réplicas HTTP. La API no bloquea por polling de Outbox/Inbox. |
| **Descartado** | Todo en un solo proceso · Un worker por topic |
| **Trade-off** | Dos despliegues; `docker-compose.yml` ya los orquesta. |

| HostedService | Intervalo | Responsabilidad |
|---------------|-----------|-----------------|
| `KafkaConsumerHostedService` | Continuo | Kafka → Inbox |
| `OutboxProcessorHostedService` | ~5 s | Outbox → Kafka |
| `InboxProcessorHostedService` | ~5 s | Inbox → procesamiento |

---

### 3.9 Redis Cache-Aside (opt-in)

| | |
|---|---|
| **Decisión** | Caché solo en queries que implementan `ICacheableQuery` |
| **Por qué** | Commands invalidan claves explícitamente (`order:{id}`, `orders:list:*`). Patrón simple, predecible y fácil de depurar. |
| **Descartado** | Cache automático en todas las queries · Write-through |
| **Trade-off** | Posible cache stampede en miss masivo; TTL de 5 min mitiga. |

---

### 3.10 Result Pattern

| | |
|---|---|
| **Decisión** | Errores de negocio como valores `Result<T>`, no excepciones |
| **Por qué** | Controllers mapean `ErrorType` → HTTP de forma predecible. El flujo feliz del handler no necesita try/catch. |
| **Descartado** | Excepciones para errores de negocio · Librerías externas de discriminated unions |
| **Trade-off** | Más tipos `Result<T>`; mayor claridad en contratos. |

| ErrorType | HTTP |
|-----------|------|
| Validation | 400 Bad Request |
| NotFound | 404 Not Found |
| Conflict | 409 Conflict |
| Unauthorized | 401 Unauthorized |
| Forbidden | 403 Forbidden |
| Unexpected | 500 Internal Server Error |

---

### 3.11 Convenciones de código

| | |
|---|---|
| **Decisión** | Tipos explícitos (`IDE0008` como error) + `Program.cs` mínimo |
| **Por qué** | Lectura uniforme en code reviews de equipos grandes. `Program.cs` delega en `AddApi()` / `UseApi()` — entry point legible en pocas líneas. |
| **Descartado** | `var` everywhere · `Program.cs` monolítico |
| **Trade-off** | Más verboso; prioriza claridad en plantilla compartida. |

---

## 4. ADRs (Architecture Decision Records)

| ADR | Decisión | Beneficio | Rechazado |
|-----|----------|-----------|-----------|
| ADR-01 | Hexagonal Architecture | Dependencias hacia el dominio | Clean 4-capas rígido |
| ADR-02 | Vertical Slice | Feature First por caso de uso | Carpetas técnicas globales |
| ADR-03 | CQRS propio | Pipelines + Behaviors explícitos | MediatR |
| ADR-04 | DDD Light | Entidades + VOs + Events | Event Sourcing |
| ADR-05 | JWT Bearer | API stateless | Session cookies |
| ADR-06 | Outbox/Inbox | Consistencia transaccional | Fire-and-forget Kafka |
| ADR-07 | Api + WorkerHost | Escalado independiente | Monoproceso |
| ADR-08 | Redis Cache-Aside | Opt-in `ICacheableQuery` | Cache global automático |
| ADR-09 | Result Pattern | Errores como valores | Excepciones de negocio |
| ADR-10 | Sin `var` (IDE0008) | Tipos explícitos en plantilla | Inferencia implícita |

---

## 5. Flujo CreateOrder con decisiones

Ejemplo real que conecta las decisiones con el código. Cada paso indica **qué decisión** lo justifica.

### Fase síncrona (API)

```mermaid
flowchart TD
    S1["1. POST /api/v1/Orders + JWT"] --> S2["2. Middleware pipeline"]
    S2 --> S3["3. CommandDispatcher"]
    S3 --> S4["4. ValidationBehavior"]
    S4 --> S5["5. TransactionBehavior"]
    S5 --> S6["6. CreateOrderHandler"]
    S6 --> S7["7. UnitOfWork.Commit"]
    S7 --> S8["8. Invalidar Redis"]
    S8 --> S9["9. Result → 201 Created"]

    S1 -.- D1["Controller delgado"]
    S2 -.- D2["Observabilidad primero"]
    S3 -.- D3["CQRS propio"]
    S4 -.- D4["FluentValidation en pipeline"]
    S5 -.- D5["TX solo en Commands"]
    S6 -.- D6["DDD Light en handler"]
    S7 -.- D7["Outbox en misma TX"]
    S8 -.- D8["Cache-Aside invalidación"]
    S9 -.- D9["Result Pattern HTTP"]
```

| Paso | Componente | Decisión | Por qué |
|------|------------|----------|---------|
| 1 | `OrdersController` | Controller delgado | Solo traduce HTTP ↔ Command. Sin lógica de negocio; reemplazable por gRPC/CLI sin cambiar handlers. |
| 2 | CorrelationId → Logging → JWT | Observabilidad primero | Trazabilidad completa hasta Kafka. `GlobalExceptionMiddleware` para lo inesperado; `Result` para lo esperado. |
| 3 | `ICommandDispatcher` | CQRS propio | Un punto de entrada; behaviors en orden fijo sin atributos ocultos. |
| 4 | `CreateOrderValidator` | FluentValidation en pipeline | Valida antes de abrir TX SQL. `Result.Failure(Validation)` → 400. |
| 5 | `TransactionBehavior` | TX solo en Commands | Queries no necesitan transacción. Order + Outbox en una sola TX. |
| 6 | `CreateOrderHandler` | DDD Light | Valida Customer/Products, `Order.Create()`, reduce stock, escribe Outbox. Dominio encapsula reglas. |
| 7 | `AppDbContext` + `OutboxWriter` | Outbox en misma TX | Si Commit falla, ni Order ni evento existen. Si ok, evento garantizado aunque Kafka caiga. |
| 8 | `ICacheService` | Cache-Aside invalidación | Elimina `order:{id}` y `orders:list:*`. Próxima lectura repuebla desde SQL. |
| 9 | `ResultExtensions` | Result Pattern HTTP | Éxito → DTO; fallo de negocio sin excepción. Contrato API estable. |

### Fase asíncrona (WorkerHost)

```mermaid
flowchart TD
    A1["10. OutboxProcessor (~5s)"] --> A2["11. Kafka publish"]
    A2 --> A3["12. KafkaConsumer → Inbox"]
    A3 --> A4["13. InboxProcessor"]

    A1 -.- DA1["Proceso separado WorkerHost"]
    A2 -.- DA2["Topic por módulo"]
    A3 -.- DA3["Inbox idempotente"]
    A4 -.- DA4["Procesamiento desacoplado"]
```

| Paso | Componente | Decisión | Por qué |
|------|------------|----------|---------|
| 10 | `OutboxProcessorHostedService` | WorkerHost separado | Polling no consume threads HTTP. Batch de 20 mensajes con scope DI por iteración. |
| 11 | `KafkaProducer` | Topic por módulo | `myapp.orders.events` permite consumidores específicos. `CorrelationId` en headers. |
| 12 | `KafkaConsumerHostedService` | Inbox idempotente | `MessageId` único: duplicados se saltan. At-least-once delivery seguro. |
| 13 | `InboxProcessorHostedService` | Procesamiento desacoplado | El cliente ya recibió 201. Reacciones secundarias sin bloquear HTTP. |

### Secuencia completa

```
1. Cliente POST /api/v1/Orders + JWT
2. Middleware (CorrelationId, Logging, JWT)
3. OrdersController → CreateOrderCommand
4. CommandPipeline (Log → Validate → Transaction)
5. CreateOrderHandler: valida, crea Order, reduce stock, OutboxWriter
6. UnitOfWork.Commit → SQL (Order + Outbox en misma TX)
7. Invalida Redis
8. Result → 201 Created

--- asíncrono (WorkerHost) ---

9.  OutboxProcessor → Kafka (myapp.orders.events)
10. KafkaConsumer → InboxMessage
11. InboxProcessor → Processed
```

---

## 6. Cómo extender la plantilla

Antes de agregar un paquete NuGet, una capa nueva o un patrón distinto, revisa:

1. **¿Rompe las reglas de dependencia?** → Consulta la tabla de la sección 3.2.
2. **¿Ya existe un behavior del pipeline que resuelve eso?** → Logging, Validation, Transaction, Caching.
3. **¿El caso de uso merece su propia carpeta Vertical Slice?** → Sí, siempre.
4. **¿Necesitas publicar un evento?** → Usa `IOutboxWriter` dentro de un Command, nunca publiques directo a Kafka desde el handler.
5. **¿Necesitas caché en una lectura?** → Implementa `ICacheableQuery` e invalida en el Command correspondiente.
6. **¿Error esperado de negocio?** → `Result.Failure(...)`, no `throw`.

### Checklist para un nuevo módulo

```
NuevoModulo/
  Commands/
    CreateNuevoModulo/
      CreateNuevoModuloCommand.cs
      CreateNuevoModuloHandler.cs
      CreateNuevoModuloValidator.cs
      CreateNuevoModuloResponse.cs
  Queries/
    GetNuevoModulo/
      ...
```

En `Domain`: entidad, eventos, `INuevoModuloRepository`.
En `Infrastructure`: configuración EF, repositorio, topic Kafka si aplica.
En `Api`: controller V1 con `[Authorize]`.

---

*Documento generado para la plantilla MyApp Enterprise. Versión visual interactiva disponible en el Canvas `myapp-decisiones-flujo.canvas.tsx`.*
