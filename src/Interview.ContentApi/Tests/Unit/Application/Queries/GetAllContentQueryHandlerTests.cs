namespace Interview.ContentApi.Tests.Unit.Application.Queries
{
    using Interview.ContentApi.Application.DTOs;
    using Interview.ContentApi.Application.Queries;
    using Interview.ContentApi.Domain.Entities;
    using Interview.ContentApi.Domain.Repositories;
    using FluentAssertions;
    using NSubstitute;
    using Xunit;

    public class GetAllContentQueryHandlerTests
    {
        private readonly IContentItemRepository repository = Substitute.For<IContentItemRepository>();

        [Fact]
        public async Task Handle_WhenRepositoryReturnsItems_ShouldMapToDtos()
        {
            // Arrange
            var items = new List<ContentItem>
            {
                ContentItem.Create("c1", "Title 1", "Body 1", "Author 1"),
                ContentItem.Create("c2", "Title 2", "Body 2", "Author 2"),
            };

            this.repository.GetAllAsync(Arg.Any<CancellationToken>())
                .Returns(items);

            var handler = new GetAllContentQueryHandler(this.repository);

            // Act
            var result = await handler.Handle(new GetAllContentQuery(), CancellationToken.None);

            // Assert
            result.Should().HaveCount(2);
            result[0].Id.Should().Be("c1");
            result[1].Id.Should().Be("c2");
        }

        [Fact]
        public async Task Handle_WhenRepositoryReturnsEmpty_ShouldReturnEmptyList()
        {
            // Arrange
            this.repository.GetAllAsync(Arg.Any<CancellationToken>())
                .Returns(new List<ContentItem>());

            var handler = new GetAllContentQueryHandler(this.repository);

            // Act
            var result = await handler.Handle(new GetAllContentQuery(), CancellationToken.None);

            // Assert
            result.Should().BeEmpty();
        }
    }
}
