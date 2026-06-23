namespace Interview.ContentApi.Application.Interfaces
{
    public interface IIntegrationEventPublisher
    {
        Task PublishAsync<TEvent>(TEvent integrationEvent, CancellationToken cancellationToken = default)
            where TEvent : class;
    }
}
