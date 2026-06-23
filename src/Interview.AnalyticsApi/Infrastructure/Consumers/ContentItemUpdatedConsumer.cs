namespace Interview.Analytics.Infrastructure.Consumers
{
    using Interview.Analytics.Domain.Repositories;
    using Interview.ContentApi.Application.IntegrationEvents;
    using MassTransit;
    using Microsoft.Extensions.Logging;

    public sealed class ContentItemUpdatedConsumer : IConsumer<ContentItemUpdatedIntegrationEvent>
    {
        private readonly IAnalyticsProjectionRepository repository;
        private readonly ILogger<ContentItemUpdatedConsumer> logger;

        public ContentItemUpdatedConsumer(
            IAnalyticsProjectionRepository repository,
            ILogger<ContentItemUpdatedConsumer> logger)
        {
            this.repository = repository;
            this.logger = logger;
        }

        public async Task Consume(ConsumeContext<ContentItemUpdatedIntegrationEvent> context)
        {
            var msg = context.Message;
            var projection = await this.repository.GetByContentIdAsync(msg.ContentId, context.CancellationToken);

            if (projection is null)
            {
                this.logger.LogWarning("No projection found for {ContentId}. Skipping update.", msg.ContentId);
                return;
            }

            projection.UpdateContentInfo(msg.Title);
            await this.repository.UpsertAsync(projection, context.CancellationToken);

            this.logger.LogInformation("Updated analytics projection title for {ContentId}.", msg.ContentId);
        }
    }
}
