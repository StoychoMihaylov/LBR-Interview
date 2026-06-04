namespace Interview.Analytics.Application.Queries
{
    using Interview.Analytics.Application.DTOs;
    using Interview.Analytics.Application.Interfaces;
    using MediatR;

    public sealed record GetAllReadsProxyQuery : IRequest<IReadOnlyList<ReadEventProxyDto>>;

    public sealed class GetAllReadsProxyQueryHandler
        : IRequestHandler<GetAllReadsProxyQuery, IReadOnlyList<ReadEventProxyDto>>
    {
        private readonly IReadsApiClient readsApiClient;

        public GetAllReadsProxyQueryHandler(IReadsApiClient readsApiClient)
        {
            this.readsApiClient = readsApiClient;
        }

        public Task<IReadOnlyList<ReadEventProxyDto>> Handle(
            GetAllReadsProxyQuery request,
            CancellationToken cancellationToken) =>
            this.readsApiClient.GetAllReadsAsync(cancellationToken);
    }
}
