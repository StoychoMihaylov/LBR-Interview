namespace Interview.Analytics.Application.Queries
{
    using Interview.Analytics.Application.DTOs;
    using Interview.Analytics.Domain.Repositories;
    using MediatR;

    public sealed class GetMostActiveReadersQueryHandler
        : IRequestHandler<GetMostActiveReadersQuery, IReadOnlyList<MostActiveReaderDto>>
    {
        private readonly IAnalyticsProjectionRepository repository;

        public GetMostActiveReadersQueryHandler(IAnalyticsProjectionRepository repository)
        {
            this.repository = repository;
        }

        public async Task<IReadOnlyList<MostActiveReaderDto>> Handle(
            GetMostActiveReadersQuery request,
            CancellationToken cancellationToken)
        {
            var results = await this.repository.GetMostActiveReadersAsync(request.TopN, request.ContentId, cancellationToken);

            return results
                .Select(r => new MostActiveReaderDto(r.UserName, r.ReadCount))
                .ToList();
        }
    }
}
