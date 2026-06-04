namespace Interview.ReadsApi.Infrastructure
{
    using Interview.ReadsApi.Application.IntegrationEvents;
    using Interview.ReadsApi.Application.Interfaces;
    using Interview.ReadsApi.Domain.Repositories;
    using Interview.ReadsApi.Infrastructure.Messaging;
    using Interview.ReadsApi.Infrastructure.Persistence;
    using Interview.ReadsApi.Infrastructure.Seed;
    using MassTransit;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using MongoDB.Driver;

    public static class DependencyInjection
    {
        public static IServiceCollection AddReadsApiInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("reads-db")
                ?? throw new InvalidOperationException("Connection string 'reads-db' is not configured.");

            services.AddSingleton<IMongoClient>(_ => new MongoClient(connectionString));
            services.AddSingleton<IMongoDatabase>(sp =>
                sp.GetRequiredService<IMongoClient>().GetDatabase("reads-db"));

            services.AddScoped<IReadEventRepository, ReadEventRepository>();
            services.AddScoped<IIntegrationEventPublisher, MassTransitIntegrationEventPublisher>();
            services.AddScoped<ReadEventSeeder>();

            services.AddMassTransit(x =>
            {
                x.UsingRabbitMq((ctx, cfg) =>
                {
                    cfg.Host(configuration.GetConnectionString("rabbitmq") ?? "amqp://guest:guest@localhost:5672");
                    // Pin exchange name so AnalyticsApi consumer binds to the same exchange.
                    cfg.Message<ReadEventCreatedIntegrationEvent>(m => m.SetEntityName("read-event-created"));
                    cfg.ConfigureEndpoints(ctx);
                });
            });

            return services;
        }
    }
}
