namespace Interview.ContentApi.Application.EventHandlers
{
    using Interview.ContentApi.Application.IntegrationEvents;
    using Interview.ContentApi.Application.Interfaces;
    using Interview.ContentApi.Domain.Events;
    using MediatR;

    public sealed class ContentItemUpdatedEventHandler : INotificationHandler<ContentItemUpdatedDomainEvent>
    {
        private readonly IIntegrationEventPublisher publisher;

        public ContentItemUpdatedEventHandler(IIntegrationEventPublisher publisher)
        {
            this.publisher = publisher;
        }

        public async Task Handle(ContentItemUpdatedDomainEvent notification, CancellationToken cancellationToken)
        {
            var integrationEvent = new ContentItemUpdatedIntegrationEvent(
                notification.ContentId,
                notification.Title,
                notification.UpdatedAt);

            await this.publisher.PublishAsync(integrationEvent, cancellationToken);
        }
    }
}
