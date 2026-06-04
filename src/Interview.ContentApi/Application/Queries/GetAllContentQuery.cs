namespace Interview.ContentApi.Application.Queries
{
    using Interview.ContentApi.Application.DTOs;
    using MediatR;

    public sealed record GetAllContentQuery : IRequest<IReadOnlyList<ContentItemDto>>;
}
