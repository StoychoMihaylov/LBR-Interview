namespace Interview.ContentApi.Infrastructure.Messaging
{
    using Interview.ContentApi.Application.Interfaces;
    using MassTransit;

    public sealed class MassTransitIntegrationEventPublisher : IIntegrationEventPublisher
    {
        private readonly IPublishEndpoint publishEndpoint;

        public MassTransitIntegrationEventPublisher(IPublishEndpoint publishEndpoint)
        {
            this.publishEndpoint = publishEndpoint;
        }

        public Task PublishAsync<TEvent>(TEvent integrationEvent, CancellationToken cancellationToken = default)
            where TEvent : class =>
            this.publishEndpoint.Publish(integrationEvent, cancellationToken);
    }
}
