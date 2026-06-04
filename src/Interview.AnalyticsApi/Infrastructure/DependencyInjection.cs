namespace Interview.Analytics.Infrastructure
{
    using Interview.Analytics.Application.Interfaces;
    using Interview.Analytics.Domain.Repositories;
    using Interview.Analytics.Infrastructure.Consumers;
    using Interview.Analytics.Infrastructure.HttpClients;
    using Interview.Analytics.Infrastructure.Persistence;
    using Interview.ContentApi.Application.IntegrationEvents;
    using Interview.ReadsApi.Application.IntegrationEvents;
    using MassTransit;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using MongoDB.Driver;

    public static class DependencyInjection
    {
        public static IServiceCollection AddAnalyticsInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // MongoDB
            var connectionString = configuration.GetConnectionString("analytics-db")
                ?? throw new InvalidOperationException("Connection string 'analytics-db' is not configured.");

            services.AddSingleton<IMongoClient>(_ => new MongoClient(connectionString));
            services.AddSingleton<IMongoDatabase>(sp =>
                sp.GetRequiredService<IMongoClient>().GetDatabase("analytics-db"));

            services.AddScoped<IAnalyticsProjectionRepository, AnalyticsProjectionRepository>();

            // Typed HTTP clients — base addresses use Aspire service discovery names
            services.AddHttpClient<IContentApiClient, ContentApiClient>(client =>
            {
                client.BaseAddress = new Uri("https+http://content-api");
            }).AddServiceDiscovery();

            services.AddHttpClient<IReadsApiClient, ReadsApiClient>(client =>
            {
                client.BaseAddress = new Uri("https+http://reads-api");
            }).AddServiceDiscovery();

            // MassTransit (consumers for integration events from ContentApi and ReadsApi)
            services.AddMassTransit(x =>
            {
                x.AddConsumer<ContentItemCreatedConsumer>();
                x.AddConsumer<ContentItemUpdatedConsumer>();
                x.AddConsumer<ReadEventCreatedConsumer>();

                x.UsingRabbitMq((ctx, cfg) =>
                {
                    cfg.Host(configuration.GetConnectionString("rabbitmq") ?? "amqp://guest:guest@localhost:5672");
                    // Pin exchange names to simple strings — must match what the publishers set.
                    // The contract types (defined in Infrastructure/Contracts/) mirror the publisher's
                    // exact namespace+classname so the MassTransit message type URN header matches.
                    cfg.Message<ContentItemCreatedIntegrationEvent>(m => m.SetEntityName("content-item-created"));
                    cfg.Message<ContentItemUpdatedIntegrationEvent>(m => m.SetEntityName("content-item-updated"));
                    cfg.Message<ReadEventCreatedIntegrationEvent>(m => m.SetEntityName("read-event-created"));
                    cfg.ConfigureEndpoints(ctx);
                });
            });

            return services;
        }
    }
}
