namespace Interview.ReadsApi.Tests.Unit.Domain
{
    using Interview.ReadsApi.Domain.Entities;
    using FluentAssertions;
    using Xunit;

    public class ReadEventTests
    {
        [Fact]
        public void Create_WhenValidData_ShouldRaiseDomainEvent()
        {
            // Arrange & Act
            var readEvent = ReadEvent.Create("content-1", "alice");

            // Assert
            readEvent.GetDomainEvents().Should().HaveCount(1);
            readEvent.ContentId.Value.Should().Be("content-1");
            readEvent.UserName.Value.Should().Be("alice");
            readEvent.Id.Should().NotBeNullOrEmpty();
        }

        [Fact]
        public void ClearDomainEvents_ShouldEmptyEventList()
        {
            // Arrange
            var readEvent = ReadEvent.Create("content-1", "alice");

            // Act
            readEvent.ClearDomainEvents();

            // Assert
            readEvent.GetDomainEvents().Should().BeEmpty();
        }
    }
}
