namespace Interview.ContentApi.Tests.Unit.Domain
{
    using Interview.ContentApi.Domain.Entities;
    using FluentAssertions;
    using Xunit;

    public class ContentItemTests
    {
        [Fact]
        public void Create_WhenValidData_ShouldRaiseDomainEvent()
        {
            // Arrange & Act
            var item = ContentItem.Create("content-1", "Test Title", "Test Body", "Author");

            // Assert
            item.GetDomainEvents().Should().HaveCount(1);
            item.Id.Value.Should().Be("content-1");
            item.Title.Should().Be("Test Title");
        }

        [Fact]
        public void Update_ShouldRaiseUpdatedDomainEvent()
        {
            // Arrange
            var item = ContentItem.Create("content-1", "Original", "Body", "Author");
            item.ClearDomainEvents();

            // Act
            item.Update("New Title", "New Body");

            // Assert
            item.GetDomainEvents().Should().HaveCount(1);
            item.Title.Should().Be("New Title");
            item.UpdatedAt.Should().NotBeNull();
        }

        [Fact]
        public void ClearDomainEvents_ShouldEmptyEventList()
        {
            // Arrange
            var item = ContentItem.Create("content-1", "Title", "Body", "Author");

            // Act
            item.ClearDomainEvents();

            // Assert
            item.GetDomainEvents().Should().BeEmpty();
        }
    }
}
