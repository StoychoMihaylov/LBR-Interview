namespace Interview.Analytics.Infrastructure.Consumers
{
    using Interview.Analytics.Domain.Repositories;
    using Interview.Analytics.Domain.Entities;
    using Interview.ContentApi.Application.IntegrationEvents;
    using MassTransit;
    using Microsoft.Extensions.Logging;

    public sealed class ContentItemCreatedConsumer : IConsumer<ContentItemCreatedIntegrationEvent>
    {
        private readonly IAnalyticsProjectionRepository repository;
        private readonly ILogger<ContentItemCreatedConsumer> logger;

        public ContentItemCreatedConsumer(
            IAnalyticsProjectionRepository repository,
            ILogger<ContentItemCreatedConsumer> logger)
        {
            this.repository = repository;
            this.logger = logger;
        }

        public async Task Consume(ConsumeContext<ContentItemCreatedIntegrationEvent> context)
        {
            var msg = context.Message;
            var existing = await this.repository.GetByContentIdAsync(msg.ContentId, context.CancellationToken);

            if (existing is not null)
            {
                this.logger.LogInformation("Projection for {ContentId} already exists. Skipping create.", msg.ContentId);
                return;
            }

            var projection = ContentAnalyticsProjection.Create(msg.ContentId, msg.Title, msg.Author, msg.CreatedAt);
            await this.repository.UpsertAsync(projection, context.CancellationToken);

            this.logger.LogInformation("Created analytics projection for {ContentId}.", msg.ContentId);
        }
    }
}
