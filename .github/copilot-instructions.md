# Copilot Instructions

> **Read `ARCHITECTURE.md` in the repo root** for the full architecture guide, service registry, topology diagram, integration events, and the checklist for adding new services.

## Architecture & Design Patterns

This project follows **Clean Architecture** with strict layer separation:

- **Interview.{Service}.Domain** – Entities, Value Objects, Enums, Interfaces, Domain Events, Repository contracts. No dependencies on other project layers.
- **Interview.{Service}.Application** – Commands, Queries (CQRS via MediatR), Event Handlers, Application Services, Mappers. Depends only on Domain.
- **Interview.{Service}.Infrastructure** – Persistence (MongoDB), MassTransit publishers/consumers (RabbitMQ), HTTP clients for internal service proxying, Repository implementations. Depends on Domain and Application.
- **Interview.{Service}.API** – Controllers/Minimal API endpoints, Program.cs (composition root). Depends on all layers for DI wiring.
- **Interview.{Service}.Tests** – Unit and integration tests. Mirrors the layer structure with `Unit/` and `Integration/` subfolders.

All new code **must** respect these boundaries. Never reference Infrastructure or API from Domain or Application.

### Patterns to Follow

- **DDD (Domain-Driven Design):** Rich domain entities with encapsulated behaviour, Value Objects for identity-less concepts, domain events for cross-aggregate communication. Aggregates protect their own invariants.
- **CQRS:** Separate Commands (write) and Queries (read) in the Application layer using MediatR `IRequest<T>` / `IRequestHandler<TRequest, TResponse>`. Commands mutate state; Queries read state — never mix.
- **EDD (Event-Driven Design):** Domain events are raised by aggregates and dispatched via MediatR `INotification` / `INotificationHandler`. Use domain events to decouple side-effects from the aggregate itself.
- **Repository pattern:** Repository interfaces live in Domain; implementations live in Infrastructure. MongoDB aggregation pipelines are the primary tool for high-performance reads.
- **SOLID principles:** Single responsibility, open/closed, Liskov substitution, interface segregation, dependency inversion. Always depend on abstractions (interfaces defined in Domain), not concrete implementations.
- **FluentValidation:** Every Command that mutates state must have a corresponding `AbstractValidator<TCommand>` registered as a MediatR pipeline behaviour.

### MongoDB & Performance

- MongoDB is the primary persistence store, chosen for its high-throughput document reads and native aggregation pipeline support.
- Use **aggregation pipelines** for all analytical queries (group, sort, project, match). Never load full collections into memory.
- Define indexes alongside collection registration in Infrastructure. Required indexes: `contentId` (ascending), `readDateTime` (ascending), `userName` (ascending), and compound indexes for dashboard queries.
- Use **projection** to return only the fields needed by each query.
- Repository interfaces must expose `IAsyncEnumerable<T>` for streaming large result sets where applicable.

---

## Architecture & Design Patterns

### Service: Interview.ContentApi

Internal service — source of truth for the content catalogue. Clean Architecture applied (Domain / Application / Infrastructure / API). Owns `content-db` MongoDB. **Not accessible from the browser.**
- Raises `ContentItemCreatedDomainEvent` / `ContentItemUpdatedDomainEvent` on every write (including seed).
- Application layer event handlers publish the corresponding **integration events** to RabbitMQ via `IIntegrationEventPublisher`.

### Service: Interview.ReadsApi

Internal service — source of truth for read events. Clean Architecture applied (Domain / Application / Infrastructure / API). Owns `reads-db` MongoDB. **Not accessible from the browser.**
- Raises `ReadEventCreatedDomainEvent` on every write (including seed).
- Application layer event handler publishes `ReadEventCreatedIntegrationEvent` to RabbitMQ via `IIntegrationEventPublisher`.

### Service: Interview.Analytics (BFF)

The **Backend-for-Frontend** service. Owns `analytics-db` MongoDB.
1. **MassTransit consumers** (in Infrastructure) subscribe to RabbitMQ integration events from `ContentApi` and `ReadsApi` and incrementally upsert a **denormalized projection** (one document per `contentId`, with embedded read events array) into `analytics-db`. No polling. No scheduled HTTP sync.
2. All three dashboard aggregation queries run as MongoDB **aggregation pipelines** against `analytics-db` — zero HTTP calls on the query path.
3. Raw content/reads queries are **proxied** to the respective internal service via typed HTTP clients.
4. Exposes the analytics and proxy endpoints consumed by the React dashboard.

---

## C# Code Style

### `this` keyword
Always use `this.` to access injected fields, properties, and methods within a class:
```csharp
public class MyService
{
    private readonly ILogger<MyService> logger;
    private readonly IMyRepository repository;

    public MyService(ILogger<MyService> logger, IMyRepository repository)
    {
        this.logger = logger;
        this.repository = repository;
    }

    public void DoWork()
    {
        this.logger.LogInformation("Working...");
    }
}
```

### Usings inside namespace
Place `using` directives **inside** the `namespace` block, not at the top of the file:
```csharp
namespace Interview.Analytics.Application.Queries
{
    using MediatR;
    using Microsoft.Extensions.Logging;
    using System.Threading.Tasks;

    public class GetMostReadContentQuery : IRequest<IReadOnlyList<ContentReadSummaryDto>> { }
}
```

### General conventions
- Private readonly fields for injected dependencies (no underscore prefix, no `_` prefix).
- Constructor injection for all dependencies.
- Interfaces for services and repositories are defined in the Domain layer.
- `CancellationToken` must be threaded through all async operations.
- Use expression-bodied members for simple single-line methods/properties.
- Prefer `async`/`await` over `.Result` or `.Wait()`.
- Value Objects are `sealed record` types with private constructors and a static `Create(...)` factory method that validates input.
- Domain entities are `sealed class` types with private/protected setters and factory methods.
- Never expose raw `IQueryable` or `IMongoCollection` outside of Infrastructure.

### File & folder naming
- One class per file; file name matches class name.
- Folders mirror namespaces exactly.
- Command files: `{Verb}{Noun}Command.cs` + `{Verb}{Noun}CommandHandler.cs`.
- Query files: `Get{Noun}Query.cs` + `Get{Noun}QueryHandler.cs`.
- Validator files: `{Command/Query}Validator.cs`.
- Domain event files: `{Noun}{PastTense}DomainEvent.cs`.

---

## Testing

**Every new piece of code must have corresponding tests.** Both:

- **Unit tests** – Test individual classes/methods in isolation with mocked dependencies (use `Moq` or `NSubstitute`).
- **Integration tests** – Test cross-layer behaviour using a real (Testcontainers) MongoDB instance.

Tests live in `Interview.Analytics.Tests`. Follow naming conventions:
- Test class: `{ClassUnderTest}Tests.cs`
- Test method: `{MethodName}_When{Condition}_Should{ExpectedOutcome}`
- Unit tests go in `Unit/` subfolder, integration tests in `Integration/` subfolder.

### Test project structure
```
Interview.Analytics.Tests/
  Unit/
    Domain/
    Application/
      Queries/
      Commands/
  Integration/
    Infrastructure/
      Repositories/
```

---

## React / TypeScript (Frontend)

The React dashboard lives in `frontend/interview-dashboard/`.

- **React 18+** with **TypeScript strict mode**.
- **Vite** as the build tool.
- **Feature-folder architecture** — all code is organised by feature, not by type.
- Charts: Recharts or Nivo.
- Styling: CSS Modules (one `.module.css` per page/component).
- State: React Query (`@tanstack/react-query`) for server state; React context or `useState` for UI state.
- Tests: Vitest + React Testing Library.

### Feature-Folder Structure

Every feature lives in its own folder under `src/features/`. Each folder exposes a **public API via a barrel `index.ts`** — nothing outside the folder imports directly from internal files.

```
frontend/interview-dashboard/src/
  common/
    api.ts              ← base fetch/axios wrapper (used by all feature api.ts files)
    types.ts            ← shared DTO types mirroring backend response shapes
  features/
    {feature}/
      index.ts                          ← barrel export (re-exports public API only)
      api.ts                            ← HTTP calls using ../common/api
      models.ts                         ← TypeScript interfaces/types for this feature
      {Feature}Page.tsx                 ← Page component
      {Feature}Page.module.css          ← Scoped styles for the page
  app/
    App.tsx
    main.tsx
  index.html
```

### Feature Conventions

- **`index.ts`** — only re-exports what other features or the app shell need. Never import across features except through `index.ts`.
- **`api.ts`** — all HTTP calls for the feature; uses the shared `common/api.ts` base client. No raw `fetch` calls in components or hooks.
- **`models.ts`** — TypeScript interfaces and types scoped to this feature. Shared types belong in `common/types.ts`.
- **`{Feature}Page.tsx`** — the route-level component; composes sub-components and hooks.
- **`{Feature}Page.css`** — CSS Module scoped to the page; import as `styles` inside the component.
- Sub-components used only within a feature live inside the same feature folder (no shared `components/` unless truly generic).
- Hooks used only within a feature live inside the feature folder as `use{Feature}.ts`.
