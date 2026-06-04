namespace Interview.ContentApi.Application.Queries
{
    using Interview.ContentApi.Application.DTOs;
    using Interview.ContentApi.Domain.Repositories;
    using MediatR;

    public sealed class GetAllContentQueryHandler : IRequestHandler<GetAllContentQuery, IReadOnlyList<ContentItemDto>>
    {
        private readonly IContentItemRepository repository;

        public GetAllContentQueryHandler(IContentItemRepository repository)
        {
            this.repository = repository;
        }

        public async Task<IReadOnlyList<ContentItemDto>> Handle(GetAllContentQuery request, CancellationToken cancellationToken)
        {
            var items = await this.repository.GetAllAsync(cancellationToken);

            return items.Select(i => new ContentItemDto(
                i.Id.Value,
                i.Title,
                i.Body,
                i.Author,
                i.CreatedAt,
                i.UpdatedAt)).ToList();
        }
    }
}
