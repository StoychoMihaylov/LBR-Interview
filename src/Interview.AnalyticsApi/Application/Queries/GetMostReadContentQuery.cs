namespace Interview.Analytics.Application.Queries
{
    using Interview.Analytics.Application.DTOs;
    using MediatR;

    public sealed record GetMostReadContentQuery(
        int TopN = 10,
        string? UserName = null) : IRequest<IReadOnlyList<MostReadContentDto>>;
}
