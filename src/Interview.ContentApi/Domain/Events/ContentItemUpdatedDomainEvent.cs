namespace Interview.ContentApi.Domain.Events
{
    using MediatR;

    public sealed record ContentItemUpdatedDomainEvent(
        string ContentId,
        string Title,
        DateTime UpdatedAt) : INotification;
}
