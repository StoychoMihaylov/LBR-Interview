using Interview.ContentApi.Application;
using Interview.ContentApi.Application.Queries;
using Interview.ContentApi.Infrastructure;
using Interview.ContentApi.Infrastructure.Seed;
using MediatR;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
builder.Services.AddOpenApi();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

builder.Services.AddContentApiApplication();
builder.Services.AddContentApiInfrastructure(builder.Configuration);

var app = builder.Build();

// Seed AFTER startup so RabbitMQ consumer queues in AnalyticsApi exist before events are published.
// Without this delay the seeding events are published before AnalyticsApi's consumers
// have created their queues and the messages are silently dropped.
app.Lifetime.ApplicationStarted.Register(() =>
{
    _ = Task.Run(async () =>
    {
        await Task.Delay(TimeSpan.FromSeconds(2)); // small buffer after app startup
        using var scope = app.Services.CreateScope();
        var seeder = scope.ServiceProvider.GetRequiredService<ContentItemSeeder>();
        await seeder.SeedAsync();
    });
});

app.UseCors();
app.MapDefaultEndpoints();
app.MapOpenApi();
app.MapScalarApiReference();

app.MapGet("/api/content", async (IMediator mediator, CancellationToken ct) =>
{
    var result = await mediator.Send(new GetAllContentQuery(), ct);
    return Results.Ok(result);
})
.WithName("GetAllContent")
.WithTags("Content");

app.Run();

