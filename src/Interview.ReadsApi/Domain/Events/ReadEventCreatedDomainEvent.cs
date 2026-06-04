namespace Interview.ReadsApi.Domain.Events
{
    using MediatR;

    public sealed record ReadEventCreatedDomainEvent(
        string ReadEventId,
        string ContentId,
        string UserName,
        DateTime ReadDateTime) : INotification;
}
