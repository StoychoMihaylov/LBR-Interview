namespace Interview.Analytics.Infrastructure.Consumers
{
    using Interview.Analytics.Domain.Entities;
    using Interview.Analytics.Domain.Repositories;
    using Interview.ReadsApi.Application.IntegrationEvents;
    using MassTransit;
    using Microsoft.Extensions.Logging;

    public sealed class ReadEventCreatedConsumer : IConsumer<ReadEventCreatedIntegrationEvent>
    {
        private readonly IAnalyticsProjectionRepository repository;
        private readonly ILogger<ReadEventCreatedConsumer> logger;

        public ReadEventCreatedConsumer(
            IAnalyticsProjectionRepository repository,
            ILogger<ReadEventCreatedConsumer> logger)
        {
            this.repository = repository;
            this.logger = logger;
        }

        public async Task Consume(ConsumeContext<ReadEventCreatedIntegrationEvent> context)
        {
            var msg = context.Message;
            var projection = await this.repository.GetByContentIdAsync(msg.ContentId, context.CancellationToken);

            if (projection is null)
            {
                this.logger.LogWarning(
                    "No projection found for {ContentId} when processing ReadEvent {ReadEventId}. Creating placeholder.",
                    msg.ContentId,
                    msg.ReadEventId);

                // Create a minimal projection so reads aren't lost if content event arrives later
                projection = ContentAnalyticsProjection.Create(msg.ContentId, string.Empty, string.Empty, DateTime.UtcNow);
            }

            projection.AddRead(msg.ReadEventId, msg.UserName, msg.ReadDateTime);
            await this.repository.UpsertAsync(projection, context.CancellationToken);

            this.logger.LogInformation(
                "Added read {ReadEventId} by {UserName} to projection {ContentId}.",
                msg.ReadEventId,
                msg.UserName,
                msg.ContentId);
        }
    }
}
