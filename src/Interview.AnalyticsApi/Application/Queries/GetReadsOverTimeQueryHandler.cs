namespace Interview.Analytics.Application.Queries
{
    using Interview.Analytics.Application.DTOs;
    using Interview.Analytics.Domain.Repositories;
    using MediatR;

    public sealed class GetReadsOverTimeQueryHandler
        : IRequestHandler<GetReadsOverTimeQuery, IReadOnlyList<ReadsOverTimeDto>>
    {
        private readonly IAnalyticsProjectionRepository repository;

        public GetReadsOverTimeQueryHandler(IAnalyticsProjectionRepository repository)
        {
            this.repository = repository;
        }

        public async Task<IReadOnlyList<ReadsOverTimeDto>> Handle(
            GetReadsOverTimeQuery request,
            CancellationToken cancellationToken)
        {
            var results = await this.repository.GetReadsOverTimeAsync(request.From, request.To, request.ContentId, request.UserName, cancellationToken);

            return results
                .Select(r => new ReadsOverTimeDto(r.Date, r.ReadCount))
                .ToList();
        }
    }
}
