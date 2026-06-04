namespace Interview.Analytics.Application.Queries
{
    using Interview.Analytics.Application.DTOs;
    using Interview.Analytics.Application.Interfaces;
    using MediatR;

    public sealed record GetAllContentProxyQuery : IRequest<IReadOnlyList<ContentItemProxyDto>>;

    public sealed class GetAllContentProxyQueryHandler
        : IRequestHandler<GetAllContentProxyQuery, IReadOnlyList<ContentItemProxyDto>>
    {
        private readonly IContentApiClient contentApiClient;

        public GetAllContentProxyQueryHandler(IContentApiClient contentApiClient)
        {
            this.contentApiClient = contentApiClient;
        }

        public Task<IReadOnlyList<ContentItemProxyDto>> Handle(
            GetAllContentProxyQuery request,
            CancellationToken cancellationToken) =>
            this.contentApiClient.GetAllContentAsync(cancellationToken);
    }
}
