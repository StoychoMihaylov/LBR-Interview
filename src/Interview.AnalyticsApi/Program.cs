using Interview.Analytics.Application;
using Interview.Analytics.Application.Queries;
using Interview.Analytics.Infrastructure;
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

builder.Services.AddAnalyticsApplication();
builder.Services.AddAnalyticsInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseCors();
app.MapDefaultEndpoints();
app.MapOpenApi();
app.MapScalarApiReference();

// ── Analytics dashboard endpoints ────────────────────────────────────────────

app.MapGet("/api/analytics/most-read", async (IMediator mediator, int topN = 10, string? userName = null, CancellationToken ct = default) =>
{
    var result = await mediator.Send(new GetMostReadContentQuery(topN, userName), ct);
    return Results.Ok(result);
})
.WithName("GetMostReadContent")
.WithTags("Analytics");

app.MapGet("/api/analytics/reads-over-time", async (
    IMediator mediator,
    DateTime? from,
    DateTime? to,
    string? contentId = null,
    string? userName = null,
    CancellationToken ct = default) =>
{
    var fromDate = from ?? DateTime.UtcNow.AddMonths(-6);
    var toDate = to ?? DateTime.UtcNow;
    var result = await mediator.Send(new GetReadsOverTimeQuery(fromDate, toDate, contentId, userName), ct);
    return Results.Ok(result);
})
.WithName("GetReadsOverTime")
.WithTags("Analytics");

app.MapGet("/api/analytics/most-active-readers", async (IMediator mediator, int topN = 10, string? contentId = null, CancellationToken ct = default) =>
{
    var result = await mediator.Send(new GetMostActiveReadersQuery(topN, contentId), ct);
    return Results.Ok(result);
})
.WithName("GetMostActiveReaders")
.WithTags("Analytics");

// ── Proxy endpoints ───────────────────────────────────────────────────────────

app.MapGet("/api/content", async (IMediator mediator, CancellationToken ct) =>
{
    var result = await mediator.Send(new GetAllContentProxyQuery(), ct);
    return Results.Ok(result);
})
.WithName("ProxyGetAllContent")
.WithTags("Proxy");

app.MapGet("/api/reads", async (IMediator mediator, CancellationToken ct) =>
{
    var result = await mediator.Send(new GetAllReadsProxyQuery(), ct);
    return Results.Ok(result);
})
.WithName("ProxyGetAllReads")
.WithTags("Proxy");

app.Run();
