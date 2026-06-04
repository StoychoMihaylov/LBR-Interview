namespace Interview.Analytics.Application.Queries
{
    using Interview.Analytics.Application.DTOs;
    using Interview.Analytics.Domain.Repositories;
    using MediatR;

    public sealed class GetMostReadContentQueryHandler
        : IRequestHandler<GetMostReadContentQuery, IReadOnlyList<MostReadContentDto>>
    {
        private readonly IAnalyticsProjectionRepository repository;

        public GetMostReadContentQueryHandler(IAnalyticsProjectionRepository repository)
        {
            this.repository = repository;
        }

        public async Task<IReadOnlyList<MostReadContentDto>> Handle(
            GetMostReadContentQuery request,
            CancellationToken cancellationToken)
        {
            var results = await this.repository.GetMostReadAsync(request.TopN, request.UserName, cancellationToken);

            return results
                .Select(r => new MostReadContentDto(r.ContentId, r.Title, r.ReadCount))
                .ToList();
        }
    }
}
