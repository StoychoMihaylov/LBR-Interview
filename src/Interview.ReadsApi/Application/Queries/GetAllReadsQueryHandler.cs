namespace Interview.ReadsApi.Application.Queries
{
    using Interview.ReadsApi.Application.DTOs;
    using Interview.ReadsApi.Domain.Repositories;
    using MediatR;

    public sealed class GetAllReadsQueryHandler : IRequestHandler<GetAllReadsQuery, IReadOnlyList<ReadEventDto>>
    {
        private readonly IReadEventRepository repository;

        public GetAllReadsQueryHandler(IReadEventRepository repository)
        {
            this.repository = repository;
        }

        public async Task<IReadOnlyList<ReadEventDto>> Handle(GetAllReadsQuery request, CancellationToken cancellationToken)
        {
            var events = await this.repository.GetAllAsync(cancellationToken);

            return events.Select(e => new ReadEventDto(
                e.Id,
                e.ContentId.Value,
                e.UserName.Value,
                e.ReadDateTime)).ToList();
        }
    }
}
