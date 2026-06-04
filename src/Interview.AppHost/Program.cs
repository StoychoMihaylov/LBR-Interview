var builder = DistributedApplication.CreateBuilder(args);

// ── Infrastructure resources ──────────────────────────────────────────────────

// Fixed RabbitMQ credentials — log into the management UI at http://localhost:15672
// user: admin   pass: password123
var rabbitUser = builder.AddParameter("rabbitmq-user", "admin");
var rabbitPassword = builder.AddParameter("rabbitmq-password", "password123", secret: true);
var rabbitMq = builder.AddRabbitMQ("rabbitmq", userName: rabbitUser, password: rabbitPassword)
    .WithManagementPlugin(port: 15672);

// Fixed MongoDB credentials — use Direct Connection mode in MongoDB Compass:
//   mongodb://admin:password123@localhost:27017   → content-db
//   mongodb://admin:password123@localhost:27018   → reads-db
//   mongodb://admin:password123@localhost:27019   → analytics-db
var mongoUser = builder.AddParameter("mongo-user", "admin");
var mongoPassword = builder.AddParameter("mongo-password", "password123", secret: true);

var contentDb = builder.AddMongoDB("content-mongo", port: 27017, userName: mongoUser, password: mongoPassword)
    .AddDatabase("content-db");

var readsDb = builder.AddMongoDB("reads-mongo", port: 27018, userName: mongoUser, password: mongoPassword)
    .AddDatabase("reads-db");

var analyticsDb = builder.AddMongoDB("analytics-mongo", port: 27019, userName: mongoUser, password: mongoPassword)
    .AddDatabase("analytics-db");

// ── Services ──────────────────────────────────────────────────────────────────

// AnalyticsApi must start FIRST so its MassTransit consumers bind their RabbitMQ queues
// before ContentApi/ReadsApi seed data and publish integration events.
// Aspire marks AnalyticsApi healthy only after its /health endpoint returns 200,
// which includes the MassTransit bus health check (all queues bound).
var analyticsApi = builder.AddProject<Projects.Interview_AnalyticsApi>("analytics-api")
    .WithReference(rabbitMq)
    .WithReference(analyticsDb)
    // WithReference for service discovery only — no WaitFor to avoid circular wait
    .WithReference(contentDb)
    .WithReference(readsDb)
    .WaitFor(rabbitMq)
    .WaitFor(analyticsDb);

// ContentApi and ReadsApi wait for AnalyticsApi to be HEALTHY before starting.
// This guarantees all consumer queues are bound before any seeding event is published.
var contentApi = builder.AddProject<Projects.Interview_ContentApi>("content-api")
    .WithReference(rabbitMq)
    .WithReference(contentDb)
    .WaitFor(rabbitMq)
    .WaitFor(contentDb)
    .WaitFor(analyticsApi);

var readsApi = builder.AddProject<Projects.Interview_ReadsApi>("reads-api")
    .WithReference(rabbitMq)
    .WithReference(readsDb)
    .WaitFor(rabbitMq)
    .WaitFor(readsDb)
    .WaitFor(analyticsApi);

builder.AddNpmApp("dashboard", "../../frontend/interview-dashboard", "dev")
    .WithReference(analyticsApi)
    .WaitFor(analyticsApi)
    .WithEnvironment("VITE_API_BASE_URL", analyticsApi.GetEndpoint("http"))
    .WithHttpEndpoint(env: "VITE_PORT", port: 5173)
    .PublishAsDockerFile();

builder.Build().Run();
