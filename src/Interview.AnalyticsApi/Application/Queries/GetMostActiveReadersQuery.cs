namespace Interview.Analytics.Application.Queries
{
    using Interview.Analytics.Application.DTOs;
    using MediatR;

    public sealed record GetMostActiveReadersQuery(
        int TopN = 10,
        string? ContentId = null) : IRequest<IReadOnlyList<MostActiveReaderDto>>;
}
