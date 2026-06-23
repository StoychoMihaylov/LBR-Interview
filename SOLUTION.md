# Solution — Interview Analytics Exercise

## How to Run

### Prerequisites
- .NET 10 SDK
- Docker (for Aspire containers — MongoDB × 3, RabbitMQ)
- Node.js 20+

### Backend
```bash
dotnet run --project src/Interview.AppHost
```
Aspire spins up all containers and services. The AnalyticsApi dashboard API is available at the URL printed in the Aspire dashboard (default ~`http://localhost:5000` after port forwarding from the `analytics-api` resource).

### Frontend
```bash
cd frontend/interview-dashboard
cp .env.example .env          # set VITE_API_BASE_URL to the AnalyticsApi URL
npm install
npm run dev
```
Open `http://localhost:5173`.

### Tests
```bash
dotnet test                   # all 3 test projects
```

---

## Architecture

### Clean Architecture (per service)

Each of the three backend services follows strict Clean Architecture layering, held inside a **single `.csproj`** file (rather than one project per layer) to keep the folder structure flat and navigation easy:

```
src/Interview.{Service}/
  Domain/          ← entities, value objects, domain events, repository interfaces
  Application/     ← CQRS commands/queries (MediatR), event handlers, DTOs, validators
  Infrastructure/  ← MongoDB repositories, MassTransit publishers/consumers, HTTP clients
  Program.cs       ← composition root
  Tests/           ← unit + integration tests (own .csproj, excluded from API build)
```

**Domain** has zero external dependencies. **Application** depends only on Domain. **Infrastructure** implements Domain interfaces. **Program.cs** wires everything.

### Service Responsibilities

| Service | Role | DB | Emits |
|---|---|---|---|
| `Interview.ContentApi` | Source of truth for content | `content-db` | `ContentItemCreated/UpdatedIntegrationEvent` |
| `Interview.ReadsApi` | Source of truth for read events | `reads-db` | `ReadEventCreatedIntegrationEvent` |
| `Interview.AnalyticsApi` | BFF / dashboard | `analytics-db` | — |

### Analytics BFF (key design decision)

AnalyticsApi owns a **denormalised projection** in `analytics-db`. MassTransit consumers listen to RabbitMQ integration events and upsert a `ContentAnalyticsProjection` document (one per `contentId`) that embeds all read events for that content. This means:

- Dashboard queries run entirely against `analytics-db` — **zero HTTP calls on the read path**.
- All three visualisation queries are MongoDB **aggregation pipelines** — no in-memory grouping.
- Writes are eventually consistent but the projection is idempotent (duplicate `readEventId` is a no-op).

### Cross-Cutting Patterns

- **CQRS via MediatR** — Commands mutate state; Queries read state. Never mixed.
- **FluentValidation pipeline behaviour** — validators run as a MediatR pre-processor.
- **Domain events → integration events** — domain events are raised inside aggregates, dispatched by MediatR `INotificationHandler`s in the Application layer, which call `IIntegrationEventPublisher` (Infrastructure impl: `IBus.Publish`).
- **Aspire service discovery** — HTTP clients use `https+http://service-name` base address + `.AddServiceDiscovery()` so Aspire resolves ports without hardcoding.
- **WaitFor** on all Aspire resource references — eliminates the MongoDB/RabbitMQ startup race condition.

---

## Visualisations

| Tab | Chart type | Primary filter | Cross-feature drill-down |
|---|---|---|---|
| Most-Read Content | Vertical bar chart | Top N | Click content row → filters Reads-Over-Time & Most-Active-Readers |
| Reads Over Time | Area chart | Date range | Respects active contentId / userName filter |
| Most-Active Readers | Horizontal bar chart | Top N | Click user row → filters Most-Read Content |

Filters are held in a shared `FilterContext` (React context). Any page that sets a filter broadcasts it; all pages read it. A yellow banner and per-page badges indicate active filters. The "Clear" button resets all.

---

## Technology Choices

| Area | Choice | Reason |
|---|---|---|
| ORM / DB driver | MongoDB.Driver 3.x | Native aggregation pipelines; denormalised projection fits read-heavy analytics |
| Messaging | MassTransit 8 + RabbitMQ | Abstracts broker; conventional consumer/publisher model; good Aspire integration |
| CQRS | MediatR 12 | Lightweight, well-known; pipeline behaviours for cross-cutting concerns |
| Validation | FluentValidation 11 | Composable; integrates cleanly as MediatR pipeline behaviour |
| Frontend state | React Query (@tanstack) | Caching, stale-while-revalidate, loading/error states without Redux |
| Charts | Recharts | Composable React components; good TypeScript types |
| Styling | CSS Modules | Scoped styles, no runtime overhead |

---

## AI Tooling

GitHub Copilot was used throughout this exercise.

---

## What I Would Improve If Had More Time

1. **Pagination** — the proxy `/api/content` and `/api/reads` endpoints return full collections; add cursor-based pagination for large datasets.
2. **Frontend tests** — tests for each page component.
3. **OpenTelemetry dashboarding** — custom metrics (reads/sec, consumer lag) visible in the Aspire dashboard.
4. **Auth** — the API is currently open; add JWT bearer auth on the AnalyticsApi public endpoints.
5. **Projection rebuild** — add a `/api/admin/rebuild-projections` endpoint that replays historical reads to recover from a corrupted `analytics-db`.
6. **Error boundaries** — wrap each feature page in a React error boundary so one failing chart doesn't crash the dashboard.
7. **Code-split the bundle** — would add lazy-loaded per feature route on front-end.
8. **Docker - k8s** - introduce docker and k8s for better production ready env and advanced traffic management, scalability etc.
9. **Outbox/Inbox Pattern** - to guarantee data consitency betweem database and message broker.
10. **Apply more manual work** - I would have focused more on manual coding for this initial design phase. Because AI tools multiply existing code by x10, keeping the initial codebase clean and high-quality is essential here.
