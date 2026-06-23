namespace Interview.ContentApi.Application.EventHandlers
{
    using Interview.ContentApi.Application.IntegrationEvents;
    using Interview.ContentApi.Application.Interfaces;
    using Interview.ContentApi.Domain.Events;
    using MediatR;

    public sealed class ContentItemCreatedEventHandler : INotificationHandler<ContentItemCreatedDomainEvent>
    {
        private readonly IIntegrationEventPublisher publisher;

        public ContentItemCreatedEventHandler(IIntegrationEventPublisher publisher)
        {
            this.publisher = publisher;
        }

        public async Task Handle(ContentItemCreatedDomainEvent notification, CancellationToken cancellationToken)
        {
            var integrationEvent = new ContentItemCreatedIntegrationEvent(
                notification.ContentId,
                notification.Title,
                notification.Author,
                notification.CreatedAt);

            await this.publisher.PublishAsync(integrationEvent, cancellationToken);
        }
    }
}
