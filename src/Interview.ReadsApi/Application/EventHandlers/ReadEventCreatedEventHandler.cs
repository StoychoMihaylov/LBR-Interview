namespace Interview.ReadsApi.Application.EventHandlers
{
    using Interview.ReadsApi.Application.IntegrationEvents;
    using Interview.ReadsApi.Application.Interfaces;
    using Interview.ReadsApi.Domain.Events;
    using MediatR;

    public sealed class ReadEventCreatedEventHandler : INotificationHandler<ReadEventCreatedDomainEvent>
    {
        private readonly IIntegrationEventPublisher publisher;

        public ReadEventCreatedEventHandler(IIntegrationEventPublisher publisher)
        {
            this.publisher = publisher;
        }

        public async Task Handle(ReadEventCreatedDomainEvent notification, CancellationToken cancellationToken)
        {
            var integrationEvent = new ReadEventCreatedIntegrationEvent(
                notification.ReadEventId,
                notification.ContentId,
                notification.UserName,
                notification.ReadDateTime);

            await this.publisher.PublishAsync(integrationEvent, cancellationToken);
        }
    }
}
