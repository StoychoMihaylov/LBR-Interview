namespace Interview.ReadsApi.Application.Queries
{
    using Interview.ReadsApi.Application.DTOs;
    using MediatR;

    public sealed record GetAllReadsQuery : IRequest<IReadOnlyList<ReadEventDto>>;
}
