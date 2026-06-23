namespace Interview.Analytics.Tests.Integration.Infrastructure.Repositories
{
    using FluentAssertions;
    using Interview.Analytics.Domain.Entities;
    using Interview.Analytics.Infrastructure.Persistence;
    using MongoDB.Driver;
    using Testcontainers.MongoDb;
    using Xunit;

    public sealed class AnalyticsProjectionRepositoryTests : IAsyncLifetime
    {
        private readonly MongoDbContainer container = new MongoDbBuilder().Build();
        private IMongoDatabase database = default!;
        private AnalyticsProjectionRepository repository = default!;

        public async Task InitializeAsync()
        {
            await this.container.StartAsync();
            var client = new MongoClient(this.container.GetConnectionString());
            this.database = client.GetDatabase("analytics-test");
            this.repository = new AnalyticsProjectionRepository(this.database);
        }

        public async Task DisposeAsync() => await this.container.DisposeAsync();

        // ── Helpers ──────────────────────────────────────────────────────────

        private static ContentAnalyticsProjection BuildProjection(
            string contentId,
            string title = "Title",
            params (string readId, string user, DateTime dt)[] reads)
        {
            var p = ContentAnalyticsProjection.Create(contentId, title, "Author", DateTime.UtcNow);
            foreach (var (rid, user, dt) in reads)
            {
                p.AddRead(rid, user, dt);
            }

            return p;
        }

        // ── GetMostReadAsync ─────────────────────────────────────────────────

        [Fact]
        public async Task GetMostReadAsync_WithNoFilter_ReturnsSortedByReadCount()
        {
            // Arrange
            var p1 = BuildProjection("c-1", "One",
                ("r1", "alice", DateTime.UtcNow),
                ("r2", "bob", DateTime.UtcNow));
            var p2 = BuildProjection("c-2", "Two",
                ("r3", "alice", DateTime.UtcNow));

            await this.repository.UpsertAsync(p1);
            await this.repository.UpsertAsync(p2);

            // Act
            var result = await this.repository.GetMostReadAsync(10, null);

            // Assert
            result.Should().HaveCount(2);
            result[0].ContentId.Should().Be("c-1");
            result[0].ReadCount.Should().Be(2);
            result[1].ContentId.Should().Be("c-2");
        }

        [Fact]
        public async Task GetMostReadAsync_WithUserNameFilter_OnlyCountsThatUsersReads()
        {
            // Arrange
            var p1 = BuildProjection("c-1", "One",
                ("r1", "alice", DateTime.UtcNow),
                ("r2", "bob", DateTime.UtcNow));
            var p2 = BuildProjection("c-2", "Two",
                ("r3", "alice", DateTime.UtcNow),
                ("r4", "alice", DateTime.UtcNow));

            await this.repository.UpsertAsync(p1);
            await this.repository.UpsertAsync(p2);

            // Act
            var result = await this.repository.GetMostReadAsync(10, "alice");

            // Assert
            result.Should().HaveCount(2);
            result[0].ContentId.Should().Be("c-2"); // alice read c-2 twice
            result[0].ReadCount.Should().Be(2);
            result[1].ContentId.Should().Be("c-1"); // alice read c-1 once
            result[1].ReadCount.Should().Be(1);
        }

        [Fact]
        public async Task GetMostReadAsync_RespectsTopN()
        {
            // Arrange
            for (var i = 1; i <= 5; i++)
            {
                var p = BuildProjection($"c-{i}", $"Title {i}",
                    ($"r{i}", "alice", DateTime.UtcNow));
                await this.repository.UpsertAsync(p);
            }

            // Act
            var result = await this.repository.GetMostReadAsync(3, null);

            // Assert
            result.Should().HaveCount(3);
        }

        // ── GetReadsOverTimeAsync ────────────────────────────────────────────

        [Fact]
        public async Task GetReadsOverTimeAsync_GroupsByDay()
        {
            // Arrange
            var day1 = new DateTime(2026, 1, 1, 10, 0, 0, DateTimeKind.Utc);
            var day2 = new DateTime(2026, 1, 2, 10, 0, 0, DateTimeKind.Utc);

            var p = BuildProjection("c-1", "One",
                ("r1", "alice", day1),
                ("r2", "bob", day1),
                ("r3", "alice", day2));

            await this.repository.UpsertAsync(p);

            var from = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var to = new DateTime(2026, 1, 3, 23, 59, 59, DateTimeKind.Utc);

            var result = await this.repository.GetReadsOverTimeAsync(
                from, to,
                null, null);

            // Assert
            result.Should().HaveCount(2);
            result[0].ReadCount.Should().Be(2); // day1
            result[1].ReadCount.Should().Be(1); // day2
        }

        [Fact]
        public async Task GetReadsOverTimeAsync_WithContentIdFilter_OnlyThatContent()
        {
            // Arrange
            var day = new DateTime(2026, 1, 1, 10, 0, 0, DateTimeKind.Utc);

            var p1 = BuildProjection("c-1", "One", ("r1", "alice", day));
            var p2 = BuildProjection("c-2", "Two", ("r2", "bob", day), ("r3", "charlie", day));

            await this.repository.UpsertAsync(p1);
            await this.repository.UpsertAsync(p2);

            // Act
            var result = await this.repository.GetReadsOverTimeAsync(
                day.AddDays(-1), day.AddDays(1), "c-2", null);

            // Assert
            result.Should().HaveCount(1);
            result[0].ReadCount.Should().Be(2);
        }

        [Fact]
        public async Task GetReadsOverTimeAsync_WithUserNameFilter_OnlyThatUser()
        {
            // Arrange
            var day = new DateTime(2026, 1, 1, 10, 0, 0, DateTimeKind.Utc);
            var p = BuildProjection("c-1", "One",
                ("r1", "alice", day),
                ("r2", "bob", day),
                ("r3", "alice", day.AddDays(1)));

            await this.repository.UpsertAsync(p);

            // Act
            var result = await this.repository.GetReadsOverTimeAsync(
                day.AddDays(-1), day.AddDays(2), null, "alice");

            // Assert
            result.Should().HaveCount(2);
            result.Sum(r => r.ReadCount).Should().Be(2); // only alice's 2 reads
        }

        // ── GetMostActiveReadersAsync ────────────────────────────────────────

        [Fact]
        public async Task GetMostActiveReadersAsync_ReturnsTopReadersSortedDesc()
        {
            // Arrange
            var p = BuildProjection("c-1", "One",
                ("r1", "alice", DateTime.UtcNow),
                ("r2", "alice", DateTime.UtcNow),
                ("r3", "bob", DateTime.UtcNow));

            await this.repository.UpsertAsync(p);

            // Act
            var result = await this.repository.GetMostActiveReadersAsync(10, null);

            // Assert
            result.Should().HaveCount(2);
            result[0].UserName.Should().Be("alice");
            result[0].ReadCount.Should().Be(2);
        }

        [Fact]
        public async Task GetMostActiveReadersAsync_WithContentIdFilter_OnlyThatContent()
        {
            // Arrange
            var p1 = BuildProjection("c-1", "One",
                ("r1", "alice", DateTime.UtcNow),
                ("r2", "alice", DateTime.UtcNow));
            var p2 = BuildProjection("c-2", "Two",
                ("r3", "bob", DateTime.UtcNow),
                ("r4", "bob", DateTime.UtcNow),
                ("r5", "bob", DateTime.UtcNow));

            await this.repository.UpsertAsync(p1);
            await this.repository.UpsertAsync(p2);

            // Act — filter to c-1 only
            var result = await this.repository.GetMostActiveReadersAsync(10, "c-1");

            // Assert
            result.Should().HaveCount(1);
            result[0].UserName.Should().Be("alice");
            result[0].ReadCount.Should().Be(2);
        }
    }
}
