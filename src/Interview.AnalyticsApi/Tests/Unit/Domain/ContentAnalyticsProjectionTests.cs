namespace Interview.Analytics.Tests.Unit.Domain
{
    using Interview.Analytics.Domain.Entities;
    using FluentAssertions;
    using Xunit;

    public class ContentAnalyticsProjectionTests
    {
        [Fact]
        public void Create_ShouldInitialiseWithZeroReads()
        {
            // Arrange & Act
            var projection = ContentAnalyticsProjection.Create("content-1", "Title", "Author", DateTime.UtcNow);

            // Assert
            projection.ContentId.Value.Should().Be("content-1");
            projection.ReadCount.Should().Be(0);
            projection.Reads.Should().BeEmpty();
        }

        [Fact]
        public void AddRead_ShouldIncrementReadCount()
        {
            // Arrange
            var projection = ContentAnalyticsProjection.Create("content-1", "Title", "Author", DateTime.UtcNow);

            // Act
            projection.AddRead("read-1", "alice", DateTime.UtcNow);
            projection.AddRead("read-2", "bob", DateTime.UtcNow);

            // Assert
            projection.ReadCount.Should().Be(2);
            projection.Reads.Should().HaveCount(2);
        }

        [Fact]
        public void AddRead_WhenSameReadEventIdTwice_ShouldBeIdempotent()
        {
            // Arrange
            var projection = ContentAnalyticsProjection.Create("content-1", "Title", "Author", DateTime.UtcNow);

            // Act
            projection.AddRead("read-1", "alice", DateTime.UtcNow);
            projection.AddRead("read-1", "alice", DateTime.UtcNow); // duplicate

            // Assert
            projection.ReadCount.Should().Be(1);
        }

        [Fact]
        public void UpdateContentInfo_ShouldUpdateTitle()
        {
            // Arrange
            var projection = ContentAnalyticsProjection.Create("content-1", "Old Title", "Author", DateTime.UtcNow);

            // Act
            projection.UpdateContentInfo("New Title");

            // Assert
            projection.Title.Should().Be("New Title");
        }
    }
}
