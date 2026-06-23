using Interview.ReadsApi.Application;
using Interview.ReadsApi.Application.Queries;
using Interview.ReadsApi.Infrastructure;
using Interview.ReadsApi.Infrastructure.Seed;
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

builder.Services.AddReadsApiApplication();
builder.Services.AddReadsApiInfrastructure(builder.Configuration);

var app = builder.Build();

// Seed AFTER startup so RabbitMQ consumer queues in AnalyticsApi exist before events are published.
app.Lifetime.ApplicationStarted.Register(() =>
{
    _ = Task.Run(async () =>
    {
        await Task.Delay(TimeSpan.FromSeconds(4)); // seed slightly after ContentApi so projections have titles when reads arrive
        using var scope = app.Services.CreateScope();
        var seeder = scope.ServiceProvider.GetRequiredService<ReadEventSeeder>();
        await seeder.SeedAsync();
    });
});

app.UseCors();
app.MapDefaultEndpoints();
app.MapOpenApi();
app.MapScalarApiReference();

app.MapGet("/api/reads", async (IMediator mediator, CancellationToken ct) =>
{
    var result = await mediator.Send(new GetAllReadsQuery(), ct);
    return Results.Ok(result);
})
.WithName("GetAllReads")
.WithTags("Reads");

app.Run();
