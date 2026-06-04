# Architecture Guide — Interview Analytics Solution

## Overview

This solution consists of **three backend services** and one React SPA, all orchestrated by .NET Aspire. Each backend service owns its own MongoDB database.

| Concern | Service | Owns its data? |
|---|---|---|
| Content catalogue source-of-truth | `Interview.ContentApi` | ✅ own MongoDB (`content-db`) |
| Read-event source-of-truth | `Interview.ReadsApi` | ✅ own MongoDB (`reads-db`) |
| Analytics read model + BFF | `Interview.Analytics` | ✅ own MongoDB (`analytics-db`) |
| Dashboard UI | `interview-dashboard` (React) | — |

### Design Decision: Where Does Aggregation Happen? How is the Read Model Kept Current?

`ContentApi` and `ReadsApi` own separate MongoDB databases. The full decision matrix:

| Option | Verdict |
|---|---|
| Frontend joins in JavaScript | ❌ Browser cannot call internal APIs; large payloads; slow |
| BFF fetches both APIs in C# on every request | ❌ 2 HTTP round-trips per dashboard load; no DB-level index benefit |
| BFF polls both APIs periodically to build read model | ❌ Wasteful; latency between event and visibility; tight coupling |
| **EDD: source services publish integration events to RabbitMQ; BFF consumes and maintains a denormalized read model in `analytics-db`** | ✅ **Chosen** |

**Chosen design:**
- `ContentApi` and `ReadsApi` publish **integration events** to RabbitMQ whenever data is created or updated (including during seed).
- `Interview.Analytics` consumes those events via **MassTransit** and upserts its `analytics-db` read model incrementally — no polling, no scheduled HTTP sync.
- Dashboard **aggregation queries** run as pure MongoDB aggregation pipelines against `analytics-db` — zero HTTP overhead.
- When the frontend needs **raw content or reads** (not aggregated), the BFF proxies to the respective internal service via typed HTTP client.

This is the highest-performance option: the read model is kept near-real-time by events, and every aggregation query hits a pre-built indexed projection.

---

## Service Registry

| Service (Aspire name) | Role | Project | MongoDB database |
|---|---|---|---|
| `content-api` | Internal — content catalogue source of truth | `Interview.ContentApi` | `content-db` |
| `reads-api` | Internal — read-event source of truth | `Interview.ReadsApi` | `reads-db` |
| `analytics-api` | BFF — analytics read model + dashboard API | `Interview.Analytics.API` | `analytics-db` |
| `rabbitmq` | Message broker — integration event bus | Aspire RabbitMQ resource | — |
| `interview-dashboard` | React SPA — dashboard UI | `frontend/interview-dashboard` | — |

---

## Solution Topology

```
┌─────────────────────────────────────────────────────────────────────────────────────┐
│                                .NET Aspire AppHost                                  │
│                                                                                     │
│  ┌──────────────────────────────┐  ┌──────────────────────────────┐                 │
│  │         content-api          │  │          reads-api           │                 │
│  │         (internal)           │  │          (internal)          │                 │
│  │  ┌────────────────────────┐  │  │  ┌────────────────────────┐  │                 │
│  │  │       content-db       │  │  │  │        reads-db        │  │                 │
│  │  │       (MongoDB)        │  │  │  │       (MongoDB)        │  │                 │
│  │  └────────────────────────┘  │  │  └────────────────────────┘  │                 │
│  │  publishes on write/seed:    │  │  publishes on write/seed:    │                 │
│  │  ContentItemCreated/Updated  │  │  ReadEventCreated            │                 │
│  └──────────────┬───────────────┘  └──────────────┬───────────────┘                 │
│                 │ integration events              │ integration events              │
│                 └─────────────────┬───────────────┘                                 │
│                                   ▼                                                 │
│                       ┌───────────────────────┐                                     │
│                       │       RabbitMQ        │                                     │
│                       │   (Aspire resource)   │                                     │
│                       └───────────┬───────────┘                                     │
│                                   │ consumes via MassTransit                        │
│                                   ▼                                                 │
│              ┌─────────────────────────────────────────┐                            │
│              │            analytics-api (BFF)          │                            │
│              │  ┌──────────────────────────────────┐   │                            │
│              │  │          analytics-db            │   │                            │
│              │  │  (MongoDB — denormalized         │   │                            │
│              │  │   read model / projection)       │   │                            │
│              │  └──────────────────────────────────┘   │                            │
│              │                                         │                            │
│              │  proxies raw queries via HTTP:          │                            │
│              │  GET /api/content → content-api         │                            │
│              │  GET /api/reads   → reads-api           │                            │
│              └─────────────────────────┬───────────────┘                            │
└────────────────────────────────────────┼────────────────────────────────────────────┘
                                         │  HTTP (CORS)
                                         ▼
                               ┌───────────────────────┐
                               │  interview-dashboard  │
                               │  (React SPA)          │
                               └───────────────────────┘
```

**Rules:**
- The React SPA **only** talks to `analytics-api`. It never calls `content-api` or `reads-api` directly.
- `content-api` and `reads-api` are internal services — no public CORS, not browser-accessible.
- `analytics-db` read model is kept current by consuming RabbitMQ integration events — **no polling**.
- Aggregated analytics queries hit `analytics-db` only (zero HTTP). Raw content/reads queries are proxied by the BFF.

---

## Clean Architecture Layers

All three backend services follow the same four-layer pattern. Project references flow inward only.

```
{Service}.Domain          (innermost — zero external dependencies)
       ↑
{Service}.Application     (depends on Domain only)
       ↑
{Service}.Infrastructure  (depends on Domain + Application)
       ↑
{Service}.API             (composition root — depends on all layers)
```

---

## Service: Interview.ContentApi

Internal service. Source of truth for the content catalogue. Publishes integration events to RabbitMQ on all write operations (including seed).

#### Domain (`Interview.ContentApi.Domain`)
- **Entity:** `ContentItem` — `ContentId` (Value Object), `Title`, `ContentDate`
- **Value Object:** `ContentId`
- **Repository Interface:** `IContentItemRepository`
- **Domain Events:** `ContentItemCreatedDomainEvent`, `ContentItemUpdatedDomainEvent`
- No external NuGet dependencies

#### Application (`Interview.ContentApi.Application`)
- **Query:** `GetAllContentQuery` → `IReadOnlyList<ContentItemDto>`
- **Handler:** `GetAllContentQueryHandler`
- **Event Handlers:** `ContentItemCreatedEventHandler`, `ContentItemUpdatedEventHandler` — translate domain events to integration events and publish via `IIntegrationEventPublisher`
- **Interface:** `IIntegrationEventPublisher` (defined in Application, implemented in Infrastructure)

#### Infrastructure (`Interview.ContentApi.Infrastructure`)
- **Repository:** `ContentItemRepository` — MongoDB, `content_items` collection in `content-db`
- **MassTransit publisher:** `RabbitMqIntegrationEventPublisher : IIntegrationEventPublisher`
- Seed: seeds `content_items` on startup and publishes `ContentItemCreatedIntegrationEvent` for each item

#### API (`Interview.ContentApi.API`)
- `GET /api/content` → dispatches `GetAllContentQuery`
- No public CORS (internal only)

---

## Service: Interview.ReadsApi

Internal service. Source of truth for read events. Publishes integration events to RabbitMQ on all write operations (including seed).

#### Domain (`Interview.ReadsApi.Domain`)
- **Entity:** `ReadEvent` — `Id`, `ContentId` (Value Object), `UserName` (Value Object), `ReadDateTime`
- **Value Objects:** `ContentId`, `UserName`
- **Repository Interface:** `IReadEventRepository`
- **Domain Event:** `ReadEventCreatedDomainEvent`
- No external NuGet dependencies

#### Application (`Interview.ReadsApi.Application`)
- **Query:** `GetAllReadsQuery` → `IReadOnlyList<ReadEventDto>`
- **Handler:** `GetAllReadsQueryHandler`
- **Event Handler:** `ReadEventCreatedEventHandler` — translates domain event to integration event and publishes via `IIntegrationEventPublisher`
- **Interface:** `IIntegrationEventPublisher` (defined in Application, implemented in Infrastructure)

#### Infrastructure (`Interview.ReadsApi.Infrastructure`)
- **Repository:** `ReadEventRepository` — MongoDB, `read_events` collection in `reads-db`
- **MassTransit publisher:** `RabbitMqIntegrationEventPublisher : IIntegrationEventPublisher`
- Seed: seeds `read_events` on startup and publishes `ReadEventCreatedIntegrationEvent` for each item

#### API (`Interview.ReadsApi.API`)
- `GET /api/reads` → dispatches `GetAllReadsQuery`
- No public CORS (internal only)

---

## Service: Interview.Analytics (BFF)

Owns a **CQRS read model** in `analytics-db`. The read model is maintained incrementally by **consuming RabbitMQ integration events** published by `ContentApi` and `ReadsApi`. There is no polling and no scheduled HTTP sync. For raw (non-aggregated) content or reads queries the BFF proxies to the respective internal service.

#### Domain (`Interview.Analytics.Domain`)
- **Aggregate Root:** `ContentAnalyticsProjection` — owns embedded `AnalyticsReadEvent[]`
- **Entities:** `ContentAnalyticsProjection`, `AnalyticsReadEvent`
- **Value Objects:** `ContentId`, `UserName`
- **Domain Event:** `ProjectionUpdatedDomainEvent`
- **Repository Interface:** `IAnalyticsProjectionRepository`
- No external NuGet dependencies

#### Application (`Interview.Analytics.Application`)
- **Integration Event Handlers (MassTransit consumers — update the read model):**
  - `ContentItemCreatedIntegrationEventHandler` — upserts projection with content metadata
  - `ContentItemUpdatedIntegrationEventHandler` — updates title/date on existing projection
  - `ReadEventCreatedIntegrationEventHandler` — appends read event to projection, increments `ReadCount`
- **Queries (aggregated analytics — zero HTTP, pure MongoDB pipeline):**
  - `GetMostReadContentQuery` → `IReadOnlyList<ContentReadSummaryDto>`
  - `GetReadsOverTimeQuery` → `IReadOnlyList<ReadsOverTimeDto>`
  - `GetMostActiveReadersQuery` → `IReadOnlyList<ReaderActivityDto>`
- **Proxy Queries (pass-through to internal services):**
  - `GetAllContentQuery` → proxied to `content-api` via `IContentApiClient`
  - `GetAllReadsQuery` → proxied to `reads-api` via `IReadsApiClient`
- **Pipeline Behaviour:** `ValidationBehaviour<TRequest, TResponse>`
- **Proxy HTTP client interfaces:** `IContentApiClient`, `IReadsApiClient`
- **Dependencies:** MediatR, FluentValidation, MassTransit contracts

#### Infrastructure (`Interview.Analytics.Infrastructure`)
- **Repository:** `AnalyticsProjectionRepository` — MongoDB, `content_analytics` collection in `analytics-db`
- Index registration at startup
- **MassTransit consumers:** `ContentItemCreatedConsumer`, `ContentItemUpdatedConsumer`, `ReadEventCreatedConsumer`
- **HTTP Clients:** `ContentApiClient`, `ReadsApiClient` (typed, Aspire service discovery — proxy only)
- **Dependencies:** MongoDB.Driver, MassTransit.RabbitMQ, Aspire client integrations

#### API (`Interview.Analytics.API`)
- `GET  /api/analytics/most-read` → dispatches `GetMostReadContentQuery`
- `GET  /api/analytics/reads-over-time` → dispatches `GetReadsOverTimeQuery`
- `GET  /api/analytics/most-active-readers` → dispatches `GetMostActiveReadersQuery`
- `GET  /api/content` → proxied to `content-api` (raw content list)
- `GET  /api/reads` → proxied to `reads-api` (raw reads list)
- CORS configured for React SPA origin
- OpenAPI + Scalar at `/scalar/v1`

---

## Domain Models

### Interview.Analytics — Read Projection (analytics-db)

```
ContentAnalyticsProjection  (Aggregate Root — one document per contentId)
  - ContentId    : ContentId   (Value Object)
  - Title        : string
  - ContentDate  : DateOnly
  - Reads        : IReadOnlyList<AnalyticsReadEvent>  ← embedded array
  - ReadCount    : int                                ← denormalized for fast sort
  - LastSyncedAt : DateTime

AnalyticsReadEvent  (embedded — NOT a separate collection)
  - UserName     : UserName    (Value Object)
  - ReadDateTime : DateTime
```

Embedding reads inside the projection document enables all three aggregation patterns without any `$lookup`:
- **Most-read content** → `$sort { readCount: -1 }, $limit N`
- **Reads over time** → `$unwind $reads, $group by date bucket`
- **Most active readers** → `$unwind $reads, $group by userName, $count`

### Interview.ContentApi — Source (content-db)

```
ContentItem
  - ContentId   : ContentId  (Value Object)
  - Title       : string
  - ContentDate : DateOnly
```

### Interview.ReadsApi — Source (reads-db)

```
ReadEvent
  - Id           : Guid
  - ContentId    : ContentId  (Value Object)
  - UserName     : UserName   (Value Object)
  - ReadDateTime : DateTime
```

### Value Objects (shared pattern, per-service)

```
ContentId  (sealed record)  — wraps non-empty string; validated in Create()
UserName   (sealed record)  — wraps non-empty string; validated in Create()
```

### Domain Events (in-process, MediatR `INotification` — per service)

```
── Interview.ContentApi ──
ContentItemCreatedDomainEvent   { ContentId, Title, ContentDate, OccurredAt }
ContentItemUpdatedDomainEvent   { ContentId, Title, ContentDate, OccurredAt }

── Interview.ReadsApi ──
ReadEventCreatedDomainEvent     { Id, ContentId, UserName, ReadDateTime, OccurredAt }

── Interview.Analytics ──
ProjectionUpdatedDomainEvent    { ContentId, OccurredAt }
```

### Integration Events (cross-service, RabbitMQ via MassTransit)

Integration events are plain DTO records — no domain logic. Published by source services after persisting to their own MongoDB. Consumed by `Interview.Analytics`.

```
── Published by Interview.ContentApi ──
ContentItemCreatedIntegrationEvent  { ContentId, Title, ContentDate }
ContentItemUpdatedIntegrationEvent  { ContentId, Title, ContentDate }

── Published by Interview.ReadsApi ──
ReadEventCreatedIntegrationEvent    { Id, ContentId, UserName, ReadDateTime }
```

Exchange/queue naming: MassTransit default convention `{Namespace}:{MessageName}`.

---

## CQRS Map — Interview.Analytics

| Type | Name | Trigger | Optional Filters | Return |
|---|---|---|---|---|
| Event Handler | `ContentItemCreatedIntegrationEventHandler` | RabbitMQ consumer | — | (upserts projection) |
| Event Handler | `ContentItemUpdatedIntegrationEventHandler` | RabbitMQ consumer | — | (updates projection) |
| Event Handler | `ReadEventCreatedIntegrationEventHandler` | RabbitMQ consumer | — | (appends to projection) |
| Query | `GetMostReadContentQuery` | HTTP GET | `top?: int` | `ContentReadSummaryDto[]` |
| Query | `GetReadsOverTimeQuery` | HTTP GET | `from?, to?, granularity` | `ReadsOverTimeDto[]` |
| Query | `GetMostActiveReadersQuery` | HTTP GET | `top?: int` | `ReaderActivityDto[]` |
| Proxy Query | `GetAllContentQuery` | HTTP GET → `content-api` | — | `ContentItemDto[]` |
| Proxy Query | `GetAllReadsQuery` | HTTP GET → `reads-api` | — | `ReadEventDto[]` |

## CQRS Map — Interview.ContentApi

| Type | Name | Return |
|---|---|---|
| Query | `GetAllContentQuery` | `ContentItemDto[]` |

## CQRS Map — Interview.ReadsApi

| Type | Name | Return |
|---|---|---|
| Query | `GetAllReadsQuery` | `ReadEventDto[]` |

---

## Integration Event Flow

### Write path — source services → RabbitMQ → analytics-db

```
[ContentApi] ContentItem created / updated
  → raises ContentItemCreated/UpdatedDomainEvent  (MediatR, in-process)
  → ContentItemCreated/UpdatedEventHandler
  → IIntegrationEventPublisher.PublishAsync(ContentItemCreated/UpdatedIntegrationEvent)
  → RabbitMQ exchange

[ReadsApi] ReadEvent created
  → raises ReadEventCreatedDomainEvent  (MediatR, in-process)
  → ReadEventCreatedEventHandler
  → IIntegrationEventPublisher.PublishAsync(ReadEventCreatedIntegrationEvent)
  → RabbitMQ exchange

[Analytics] MassTransit consumer receives integration event
  ContentItemCreatedConsumer  → upserts ContentAnalyticsProjection (content metadata only)
  ContentItemUpdatedConsumer  → updates Title / ContentDate on existing projection
  ReadEventCreatedConsumer    → $push AnalyticsReadEvent into projection.Reads
                                $inc projection.ReadCount
  → raises ProjectionUpdatedDomainEvent  (in-process, for logging / further side-effects)
```

### Query path — aggregation (analytics-api → analytics-db only, zero HTTP)

```
GET /api/analytics/most-read
  → GetMostReadContentQuery handler
  → db.content_analytics.aggregate([
      { $sort: { readCount: -1 } }, { $limit: N },
      { $project: { contentId, title, readCount } }
    ])

GET /api/analytics/reads-over-time
  → GetReadsOverTimeQuery handler
  → db.content_analytics.aggregate([
      { $unwind: '$reads' },
      { $group: { _id: { $dateTrunc: { date: '$reads.readDateTime', unit: <granularity> } },
                  count: { $sum: 1 } } },
      { $sort: { _id: 1 } }
    ])

GET /api/analytics/most-active-readers
  → GetMostActiveReadersQuery handler
  → db.content_analytics.aggregate([
      { $unwind: '$reads' },
      { $group: { _id: '$reads.userName', count: { $sum: 1 } } },
      { $sort: { count: -1 } }, { $limit: N }
    ])
```

### Proxy path — raw queries (analytics-api → internal services)

```
GET /api/content  →  IContentApiClient.GetAllAsync()  →  content-api GET /api/content
GET /api/reads    →  IReadsApiClient.GetAllAsync()    →  reads-api   GET /api/reads
```

No HTTP calls are made on the aggregation query path. HTTP calls happen only on proxy requests.

---

## MongoDB Collections & Indexes

### analytics-db (Interview.Analytics)

| Collection | Shape | Indexes |
|---|---|---|
| `content_analytics` | One document per `contentId`; embedded `reads[]` array | `contentId` ASC (unique), `readCount` DESC, `reads.readDateTime` ASC, `reads.userName` ASC |

### content-db (Interview.ContentApi)

| Collection | Indexes |
|---|---|
| `content_items` | `contentId` ASC (unique) |

### reads-db (Interview.ReadsApi)

| Collection | Indexes |
|---|---|
| `read_events` | `contentId` ASC, `userName` ASC, `readDateTime` ASC |

All analytical queries on `analytics-db` use **aggregation pipelines** (unwind, group, sort, project, limit). Never load full collections into memory.

---

## Checklist for Adding New Analytics Queries

1. Add query class + DTO in `Interview.Analytics.Application/Queries/`
2. Add handler in the same folder
3. Add `AbstractValidator` if the query accepts user-supplied input
4. Add repository method signature in `Interview.Analytics.Domain/Repositories/`
5. Implement with aggregation pipeline in `Interview.Analytics.Infrastructure/Repositories/`
6. Add Minimal API endpoint in `Interview.Analytics.API/`
7. Add unit test for the handler (`Unit/Application/Queries/`)
8. Add integration test for the repository (`Integration/Infrastructure/Repositories/`)
9. Add typed API call in `frontend/interview-dashboard/src/features/{feature}/api.ts`

---

## Frontend Architecture (`frontend/interview-dashboard`)

The frontend uses a **feature-folder architecture**. Code is organised by feature, not by type. Each feature is a self-contained unit that exposes a public API through a barrel `index.ts`. Cross-feature imports must go through `index.ts` only.

### Directory Structure

```
frontend/interview-dashboard/src/
  common/
    api.ts                        ← base fetch wrapper (used by all feature api.ts files)
    types.ts                      ← shared DTO types mirroring backend response shapes
  features/
    mostReadContent/
      index.ts                    ← barrel export
      api.ts                      ← GET /api/analytics/most-read
      models.ts                   ← MostReadContentItem, etc.
      MostReadContentPage.tsx
      MostReadContentPage.module.css
    readsOverTime/
      index.ts
      api.ts                      ← GET /api/analytics/reads-over-time
      models.ts
      ReadsOverTimePage.tsx
      ReadsOverTimePage.module.css
    mostActiveReaders/
      index.ts
      api.ts                      ← GET /api/analytics/most-active-readers
      models.ts
      MostActiveReadersPage.tsx
      MostActiveReadersPage.module.css
  app/
    App.tsx                       ← routing, layout shell
    main.tsx                      ← Vite entry point, React Query provider
  index.html
```

### Feature Folder Contract

| File | Purpose |
|---|---|
| `index.ts` | Barrel — re-exports only the public surface (page component, public types) |
| `api.ts` | All HTTP calls for this feature; uses `common/api.ts` base client |
| `models.ts` | TypeScript interfaces/types scoped to this feature |
| `{Feature}Page.tsx` | Route-level page component; composes sub-components and hooks |
| `{Feature}Page.module.css` | CSS Module scoped to the page; imported as `styles` inside the component |

### Rules

- Never import directly from inside another feature's files — always go through its `index.ts`.
- No raw `fetch` calls in components or hooks — all HTTP calls live in `api.ts`.
- Sub-components and hooks used only within a feature live inside the feature folder.
- Truly shared/generic components live in `common/` with their own `index.ts`.

### State Strategy

- **Server state:** React Query (`@tanstack/react-query`) — caching, loading, error states
- **UI state (filters, sort):** `useState` / URL search params — no global state library needed at this scale

---

## Technology Decisions

| Concern | Choice | Rationale |
|---|---|---|
| Persistence | MongoDB per service | Each service owns its data store; no shared DB coupling |
| Analytics read model | Embedded-array projection in `analytics-db` | Enables all three query types without `$lookup`; full aggregation pipeline support with indexes |
| Read model currency | RabbitMQ integration events (EDD) | Near-real-time; no polling; source services remain fully decoupled from consumers |
| Integration event bus | RabbitMQ (Aspire resource) | Battle-tested; durable queues; MassTransit provides retry/dead-letter out of the box |
| Message transport library | MassTransit | Idiomatic .NET; abstracts RabbitMQ transport; clean consumer pattern; Aspire integration |
| In-process messaging | MediatR | CQRS handlers and domain event dispatch within a single service boundary |
| Validation | FluentValidation + MediatR pipeline behaviour | Declarative, testable, separated from handlers |
| Orchestration | .NET Aspire | Built-in service discovery, per-service MongoDB + RabbitMQ resources, dashboard |
| Frontend build | Vite | Fast HMR, TypeScript first-class |
| Charts | Recharts | Lightweight, composable, React-native |
| Styling | CSS Modules | Scoped styles per feature; no global stylesheet bleed |
| Testing (backend) | xUnit + Testcontainers + NSubstitute | Real MongoDB + RabbitMQ in CI via Testcontainers; isolated unit tests |
| Testing (frontend) | Vitest + React Testing Library | Vite-native; idiomatic React testing |
