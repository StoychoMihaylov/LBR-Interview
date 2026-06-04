namespace Interview.Analytics.Application.Queries
{
    using Interview.Analytics.Application.DTOs;
    using MediatR;

    public sealed record GetReadsOverTimeQuery(
        DateTime From,
        DateTime To,
        string? ContentId = null,
        string? UserName = null) : IRequest<IReadOnlyList<ReadsOverTimeDto>>;
}
