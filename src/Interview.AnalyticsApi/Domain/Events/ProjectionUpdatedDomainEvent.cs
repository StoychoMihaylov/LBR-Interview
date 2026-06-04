namespace Interview.Analytics.Domain.Events
{
    using MediatR;

    public sealed record ProjectionUpdatedDomainEvent(string ContentId) : INotification;
}
