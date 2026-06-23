namespace Interview.ReadsApi.Infrastructure.Seed
{
    using Interview.ReadsApi.Domain.Entities;
    using Interview.ReadsApi.Domain.Repositories;
    using MediatR;
    using Microsoft.Extensions.Logging;

    public sealed class ReadEventSeeder
    {
        private readonly IReadEventRepository repository;
        private readonly IMediator mediator;
        private readonly ILogger<ReadEventSeeder> logger;

        public ReadEventSeeder(
            IReadEventRepository repository,
            IMediator mediator,
            ILogger<ReadEventSeeder> logger)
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
                this.logger.LogInformation("Read events already seeded. Skipping.");
                return;
            }

            // (contentId, userName, readDateTime) — exact spec data
            var seedData = new (string ContentId, string UserName, DateTime ReadDateTime)[]
            {
                ("content-001", "alice.johnson",   new(2025,  9, 16,  9, 12, 0, DateTimeKind.Utc)),
                ("content-001", "bob.smith",        new(2025,  9, 17, 14, 35, 0, DateTimeKind.Utc)),
                ("content-001", "charlie.davis",    new(2025,  9, 18, 10, 48, 0, DateTimeKind.Utc)),
                ("content-001", "diana.wilson",     new(2025,  9, 22, 16,  5, 0, DateTimeKind.Utc)),
                ("content-001", "fiona.taylor",     new(2025, 10,  1, 11, 20, 0, DateTimeKind.Utc)),
                ("content-001", "george.anderson",  new(2025, 10, 14,  8, 55, 0, DateTimeKind.Utc)),
                ("content-001", "alice.johnson",    new(2025, 11,  3, 19, 30, 0, DateTimeKind.Utc)),
                ("content-001", "ian.jackson",      new(2025, 12,  8, 13, 45, 0, DateTimeKind.Utc)),

                ("content-002", "charlie.davis",    new(2025, 10,  2,  8, 30, 0, DateTimeKind.Utc)),
                ("content-002", "alice.johnson",    new(2025, 10,  3, 12, 15, 0, DateTimeKind.Utc)),
                ("content-002", "edward.martinez",  new(2025, 10,  7, 15, 42, 0, DateTimeKind.Utc)),
                ("content-002", "george.anderson",  new(2025, 10, 19,  9, 10, 0, DateTimeKind.Utc)),
                ("content-002", "hannah.thomas",    new(2025, 11,  2, 17, 28, 0, DateTimeKind.Utc)),
                ("content-002", "ian.jackson",      new(2025, 12, 14, 10,  5, 0, DateTimeKind.Utc)),

                ("content-003", "alice.johnson",    new(2025, 10, 12, 18,  5, 0, DateTimeKind.Utc)),
                ("content-003", "bob.smith",        new(2025, 10, 13,  9, 22, 0, DateTimeKind.Utc)),
                ("content-003", "charlie.davis",    new(2025, 10, 13, 14, 50, 0, DateTimeKind.Utc)),
                ("content-003", "diana.wilson",     new(2025, 10, 14, 11, 15, 0, DateTimeKind.Utc)),
                ("content-003", "edward.martinez",  new(2025, 10, 15,  8, 40, 0, DateTimeKind.Utc)),
                ("content-003", "fiona.taylor",     new(2025, 10, 16, 16, 33, 0, DateTimeKind.Utc)),
                ("content-003", "george.anderson",  new(2025, 10, 18, 10, 12, 0, DateTimeKind.Utc)),
                ("content-003", "hannah.thomas",    new(2025, 10, 21, 13, 55, 0, DateTimeKind.Utc)),
                ("content-003", "ian.jackson",      new(2025, 10, 25,  9,  8, 0, DateTimeKind.Utc)),
                ("content-003", "julia.white",      new(2025, 10, 30, 15, 20, 0, DateTimeKind.Utc)),
                ("content-003", "alice.johnson",    new(2025, 11,  5, 12, 45, 0, DateTimeKind.Utc)),
                ("content-003", "charlie.davis",    new(2025, 11, 12, 17, 10, 0, DateTimeKind.Utc)),
                ("content-003", "bob.smith",        new(2025, 12,  1,  8, 30, 0, DateTimeKind.Utc)),
                ("content-003", "diana.wilson",     new(2025, 12, 20, 14, 18, 0, DateTimeKind.Utc)),
                ("content-003", "edward.martinez",  new(2026,  1,  8, 10, 55, 0, DateTimeKind.Utc)),

                ("content-004", "bob.smith",        new(2025, 10, 30, 11, 40, 0, DateTimeKind.Utc)),
                ("content-004", "diana.wilson",     new(2025, 11,  5, 14, 22, 0, DateTimeKind.Utc)),
                ("content-004", "george.anderson",  new(2025, 11, 18,  9, 35, 0, DateTimeKind.Utc)),
                ("content-004", "charlie.davis",    new(2025, 12,  3, 16, 50, 0, DateTimeKind.Utc)),

                ("content-005", "alice.johnson",    new(2025, 11,  6,  8, 15, 0, DateTimeKind.Utc)),
                ("content-005", "charlie.davis",    new(2025, 11,  6, 14, 30, 0, DateTimeKind.Utc)),
                ("content-005", "edward.martinez",  new(2025, 11,  8, 10, 45, 0, DateTimeKind.Utc)),
                ("content-005", "fiona.taylor",     new(2025, 11, 10, 13, 20, 0, DateTimeKind.Utc)),
                ("content-005", "ian.jackson",      new(2025, 11, 14,  9, 55, 0, DateTimeKind.Utc)),
                ("content-005", "julia.white",      new(2025, 11, 19, 16, 10, 0, DateTimeKind.Utc)),
                ("content-005", "bob.smith",        new(2025, 11, 25, 11, 38, 0, DateTimeKind.Utc)),
                ("content-005", "diana.wilson",     new(2025, 12,  2, 15,  5, 0, DateTimeKind.Utc)),
                ("content-005", "alice.johnson",    new(2025, 12, 18,  8, 42, 0, DateTimeKind.Utc)),
                ("content-005", "hannah.thomas",    new(2026,  1,  7, 12, 28, 0, DateTimeKind.Utc)),

                ("content-006", "alice.johnson",    new(2025, 11, 19,  9, 30, 0, DateTimeKind.Utc)),
                ("content-006", "bob.smith",        new(2025, 11, 20, 14, 15, 0, DateTimeKind.Utc)),
                ("content-006", "charlie.davis",    new(2025, 11, 22, 11, 48, 0, DateTimeKind.Utc)),
                ("content-006", "diana.wilson",     new(2025, 11, 28, 16, 20, 0, DateTimeKind.Utc)),
                ("content-006", "edward.martinez",  new(2025, 12,  5, 10, 35, 0, DateTimeKind.Utc)),
                ("content-006", "fiona.taylor",     new(2025, 12, 15, 13, 50, 0, DateTimeKind.Utc)),
                ("content-006", "george.anderson",  new(2026,  1,  9,  8, 22, 0, DateTimeKind.Utc)),

                ("content-007", "alice.johnson",    new(2025, 12,  1, 19, 10, 0, DateTimeKind.Utc)),
                ("content-007", "bob.smith",        new(2025, 12,  2,  8, 45, 0, DateTimeKind.Utc)),
                ("content-007", "charlie.davis",    new(2025, 12,  2, 12, 30, 0, DateTimeKind.Utc)),
                ("content-007", "diana.wilson",     new(2025, 12,  3, 10, 15, 0, DateTimeKind.Utc)),
                ("content-007", "edward.martinez",  new(2025, 12,  3, 15, 55, 0, DateTimeKind.Utc)),
                ("content-007", "fiona.taylor",     new(2025, 12,  4,  9, 20, 0, DateTimeKind.Utc)),
                ("content-007", "george.anderson",  new(2025, 12,  5, 14, 40, 0, DateTimeKind.Utc)),
                ("content-007", "hannah.thomas",    new(2025, 12,  6, 11,  8, 0, DateTimeKind.Utc)),
                ("content-007", "ian.jackson",      new(2025, 12,  8, 16, 35, 0, DateTimeKind.Utc)),
                ("content-007", "julia.white",      new(2025, 12, 10,  8, 50, 0, DateTimeKind.Utc)),
                ("content-007", "alice.johnson",    new(2025, 12, 14, 13, 25, 0, DateTimeKind.Utc)),
                ("content-007", "bob.smith",        new(2025, 12, 19, 10, 12, 0, DateTimeKind.Utc)),
                ("content-007", "charlie.davis",    new(2025, 12, 28, 15, 48, 0, DateTimeKind.Utc)),
                ("content-007", "edward.martinez",  new(2026,  1,  5,  9, 30, 0, DateTimeKind.Utc)),
                ("content-007", "diana.wilson",     new(2026,  1, 15, 14, 18, 0, DateTimeKind.Utc)),
                ("content-007", "fiona.taylor",     new(2026,  1, 22, 11, 42, 0, DateTimeKind.Utc)),
                ("content-007", "alice.johnson",    new(2026,  2,  3, 17,  5, 0, DateTimeKind.Utc)),
                ("content-007", "charlie.davis",    new(2026,  2, 18,  8, 38, 0, DateTimeKind.Utc)),

                ("content-008", "charlie.davis",    new(2025, 12, 17, 10, 25, 0, DateTimeKind.Utc)),
                ("content-008", "fiona.taylor",     new(2026,  1,  4, 14, 50, 0, DateTimeKind.Utc)),
                ("content-008", "hannah.thomas",    new(2026,  1, 20,  9, 15, 0, DateTimeKind.Utc)),

                ("content-009", "alice.johnson",    new(2026,  1, 11,  8, 20, 0, DateTimeKind.Utc)),
                ("content-009", "bob.smith",        new(2026,  1, 12, 13, 45, 0, DateTimeKind.Utc)),
                ("content-009", "charlie.davis",    new(2026,  1, 13, 10, 30, 0, DateTimeKind.Utc)),
                ("content-009", "diana.wilson",     new(2026,  1, 15, 15, 12, 0, DateTimeKind.Utc)),
                ("content-009", "edward.martinez",  new(2026,  1, 18,  9, 55, 0, DateTimeKind.Utc)),
                ("content-009", "fiona.taylor",     new(2026,  1, 22, 14, 28, 0, DateTimeKind.Utc)),
                ("content-009", "george.anderson",  new(2026,  1, 28, 11, 40, 0, DateTimeKind.Utc)),
                ("content-009", "hannah.thomas",    new(2026,  2,  5, 16,  8, 0, DateTimeKind.Utc)),
                ("content-009", "alice.johnson",    new(2026,  2, 20, 10, 35, 0, DateTimeKind.Utc)),

                ("content-010", "alice.johnson",    new(2026,  1, 26,  9, 10, 0, DateTimeKind.Utc)),
                ("content-010", "charlie.davis",    new(2026,  1, 28, 14, 22, 0, DateTimeKind.Utc)),
                ("content-010", "edward.martinez",  new(2026,  2,  3, 11, 48, 0, DateTimeKind.Utc)),
                ("content-010", "julia.white",      new(2026,  2, 12, 15, 30, 0, DateTimeKind.Utc)),
                ("content-010", "bob.smith",        new(2026,  2, 25,  8, 55, 0, DateTimeKind.Utc)),

                ("content-011", "bob.smith",        new(2026,  2,  9, 10, 15, 0, DateTimeKind.Utc)),
                ("content-011", "diana.wilson",     new(2026,  2, 10, 14, 42, 0, DateTimeKind.Utc)),
                ("content-011", "fiona.taylor",     new(2026,  2, 13,  9, 28, 0, DateTimeKind.Utc)),
                ("content-011", "george.anderson",  new(2026,  2, 17, 16, 50, 0, DateTimeKind.Utc)),
                ("content-011", "hannah.thomas",    new(2026,  2, 21, 11, 15, 0, DateTimeKind.Utc)),
                ("content-011", "ian.jackson",      new(2026,  3,  1, 13, 38, 0, DateTimeKind.Utc)),

                ("content-012", "alice.johnson",    new(2026,  2, 22, 18,  5, 0, DateTimeKind.Utc)),
                ("content-012", "charlie.davis",    new(2026,  2, 23,  9, 30, 0, DateTimeKind.Utc)),
                ("content-012", "diana.wilson",     new(2026,  2, 23, 14, 48, 0, DateTimeKind.Utc)),
                ("content-012", "edward.martinez",  new(2026,  2, 24, 10, 20, 0, DateTimeKind.Utc)),
                ("content-012", "bob.smith",        new(2026,  2, 25, 15, 35, 0, DateTimeKind.Utc)),
                ("content-012", "fiona.taylor",     new(2026,  2, 26,  8, 12, 0, DateTimeKind.Utc)),
                ("content-012", "george.anderson",  new(2026,  2, 27, 13, 45, 0, DateTimeKind.Utc)),
                ("content-012", "hannah.thomas",    new(2026,  2, 28, 11, 58, 0, DateTimeKind.Utc)),
                ("content-012", "ian.jackson",      new(2026,  3,  2, 16, 22, 0, DateTimeKind.Utc)),
                ("content-012", "julia.white",      new(2026,  3,  4,  9, 40, 0, DateTimeKind.Utc)),
                ("content-012", "alice.johnson",    new(2026,  3,  6, 14, 15, 0, DateTimeKind.Utc)),
                ("content-012", "charlie.davis",    new(2026,  3,  8, 10, 50, 0, DateTimeKind.Utc)),
            };

            foreach (var entry in seedData)
            {
                var readEvent = ReadEvent.RestoreWithTime(entry.ContentId, entry.UserName, entry.ReadDateTime);
                await this.repository.AddAsync(readEvent, cancellationToken);

                foreach (var domainEvent in readEvent.GetDomainEvents())
                {
                    await this.mediator.Publish(domainEvent, cancellationToken);
                }

                readEvent.ClearDomainEvents();
            }

            this.logger.LogInformation("Seeded {Count} read events.", seedData.Length);
        }
    }
}
