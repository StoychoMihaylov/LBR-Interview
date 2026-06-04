namespace Interview.ContentApi.Domain.Events
{
    using MediatR;

    public sealed record ContentItemCreatedDomainEvent(
        string ContentId,
        string Title,
        string Author,
        DateTime CreatedAt) : INotification;
}
