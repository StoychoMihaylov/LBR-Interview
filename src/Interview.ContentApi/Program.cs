using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
builder.Services.AddOpenApi();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();
app.UseCors();
app.MapDefaultEndpoints();
app.MapOpenApi();
app.MapScalarApiReference();

app.MapGet("/api/content", () => ContentData.GetAll());

app.Run();

public static class ContentData
{
    public static IReadOnlyList<ContentRecord> GetAll() => Content;

    private static readonly ContentRecord[] Content =
    [
        new("content-001", new DateOnly(2025, 9, 15), "Getting Started with React Hooks"),
        new("content-002", new DateOnly(2025, 10, 1), "Understanding SQL Server Indexing"),
        new("content-003", new DateOnly(2025, 10, 12), "Building REST APIs with ASP.NET Core"),
        new("content-004", new DateOnly(2025, 10, 28), "CSS Grid Layout Deep Dive"),
        new("content-005", new DateOnly(2025, 11, 5), "Authentication Best Practices"),
        new("content-006", new DateOnly(2025, 11, 18), "Performance Tuning SQL Queries"),
        new("content-007", new DateOnly(2025, 12, 1), "State Management in React"),
        new("content-008", new DateOnly(2025, 12, 15), "Microservices Architecture Patterns"),
        new("content-009", new DateOnly(2026, 1, 10), "TypeScript Advanced Types"),
        new("content-010", new DateOnly(2026, 1, 25), "Docker for .NET Developers"),
        new("content-011", new DateOnly(2026, 2, 8), "Unit Testing React Components"),
        new("content-012", new DateOnly(2026, 2, 22), "Entity Framework Core Performance Tips"),
    ];
}

public record ContentRecord(string ContentId, DateOnly ContentDate, string Title);
