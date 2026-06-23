namespace Interview.ContentApi.Infrastructure.Seed
{
    using Interview.ContentApi.Domain.Entities;
    using Interview.ContentApi.Domain.Repositories;
    using MediatR;
    using Microsoft.Extensions.Logging;

    public sealed class ContentItemSeeder
    {
        private readonly IContentItemRepository repository;
        private readonly IMediator mediator;
        private readonly ILogger<ContentItemSeeder> logger;

        public ContentItemSeeder(
            IContentItemRepository repository,
            IMediator mediator,
            ILogger<ContentItemSeeder> logger)
        {
            this.repository = repository;
            this.mediator = mediator;
            this.logger = logger;
        }

        public async Task SeedAsync(CancellationToken cancellationToken = default)
        {
            var existing = await this.repository.GetAllAsync(cancellationToken);
            if (existing.Count > 0)
            {
                this.logger.LogInformation("Content items already seeded. Skipping.");
                return;
            }

            var items = new[]
            {
                ContentItem.Create("content-001", "Getting Started with React Hooks",             "Getting Started with React Hooks",             "system", new DateTime(2025,  9, 15, 0, 0, 0, DateTimeKind.Utc)),
                ContentItem.Create("content-002", "Understanding SQL Server Indexing",            "Understanding SQL Server Indexing",            "system", new DateTime(2025, 10,  1, 0, 0, 0, DateTimeKind.Utc)),
                ContentItem.Create("content-003", "Building REST APIs with ASP.NET Core",         "Building REST APIs with ASP.NET Core",         "system", new DateTime(2025, 10, 12, 0, 0, 0, DateTimeKind.Utc)),
                ContentItem.Create("content-004", "CSS Grid Layout Deep Dive",                    "CSS Grid Layout Deep Dive",                    "system", new DateTime(2025, 10, 28, 0, 0, 0, DateTimeKind.Utc)),
                ContentItem.Create("content-005", "Authentication Best Practices",                "Authentication Best Practices",                "system", new DateTime(2025, 11,  5, 0, 0, 0, DateTimeKind.Utc)),
                ContentItem.Create("content-006", "Performance Tuning SQL Queries",               "Performance Tuning SQL Queries",               "system", new DateTime(2025, 11, 18, 0, 0, 0, DateTimeKind.Utc)),
                ContentItem.Create("content-007", "State Management in React",                    "State Management in React",                    "system", new DateTime(2025, 12,  1, 0, 0, 0, DateTimeKind.Utc)),
                ContentItem.Create("content-008", "Microservices Architecture Patterns",          "Microservices Architecture Patterns",          "system", new DateTime(2025, 12, 15, 0, 0, 0, DateTimeKind.Utc)),
                ContentItem.Create("content-009", "TypeScript Advanced Types",                    "TypeScript Advanced Types",                    "system", new DateTime(2026,  1, 10, 0, 0, 0, DateTimeKind.Utc)),
                ContentItem.Create("content-010", "Docker for .NET Developers",                   "Docker for .NET Developers",                   "system", new DateTime(2026,  1, 25, 0, 0, 0, DateTimeKind.Utc)),
                ContentItem.Create("content-011", "Unit Testing React Components",                "Unit Testing React Components",                "system", new DateTime(2026,  2,  8, 0, 0, 0, DateTimeKind.Utc)),
                ContentItem.Create("content-012", "Entity Framework Core Performance Tips",       "Entity Framework Core Performance Tips",       "system", new DateTime(2026,  2, 22, 0, 0, 0, DateTimeKind.Utc)),
            };

            foreach (var item in items)
            {
                await this.repository.AddAsync(item, cancellationToken);

                foreach (var domainEvent in item.GetDomainEvents())
                {
                    await this.mediator.Publish(domainEvent, cancellationToken);
                }

                item.ClearDomainEvents();

                this.logger.LogInformation("Seeded content item {ContentId}", item.Id.Value);
            }
        }
    }
}
