namespace Interview.ContentApi.Infrastructure
{
    using Interview.ContentApi.Application.IntegrationEvents;
    using Interview.ContentApi.Application.Interfaces;
    using Interview.ContentApi.Domain.Repositories;
    using Interview.ContentApi.Infrastructure.Messaging;
    using Interview.ContentApi.Infrastructure.Persistence;
    using Interview.ContentApi.Infrastructure.Seed;
    using MassTransit;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using MongoDB.Driver;

    public static class DependencyInjection
    {
        public static IServiceCollection AddContentApiInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("content-db")
                ?? throw new InvalidOperationException("Connection string 'content-db' is not configured.");

            services.AddSingleton<IMongoClient>(_ => new MongoClient(connectionString));
            services.AddSingleton<IMongoDatabase>(sp =>
                sp.GetRequiredService<IMongoClient>().GetDatabase("content-db"));

            services.AddScoped<IContentItemRepository, ContentItemRepository>();
            services.AddScoped<IIntegrationEventPublisher, MassTransitIntegrationEventPublisher>();
            services.AddScoped<ContentItemSeeder>();

            services.AddMassTransit(x =>
            {
                x.UsingRabbitMq((ctx, cfg) =>
                {
                    cfg.Host(configuration.GetConnectionString("rabbitmq") ?? "amqp://guest:guest@localhost:5672");
                    // Pin exchange names so AnalyticsApi consumers bind to the same exchange
                    // regardless of the type's namespace on either side.
                    cfg.Message<ContentItemCreatedIntegrationEvent>(m => m.SetEntityName("content-item-created"));
                    cfg.Message<ContentItemUpdatedIntegrationEvent>(m => m.SetEntityName("content-item-updated"));
                    cfg.ConfigureEndpoints(ctx);
                });
            });

            return services;
        }
    }
}
