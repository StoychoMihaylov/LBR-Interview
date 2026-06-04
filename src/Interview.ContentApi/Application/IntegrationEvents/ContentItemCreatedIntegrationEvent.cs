namespace Interview.ContentApi.Application.IntegrationEvents
{
    public sealed record ContentItemCreatedIntegrationEvent(
        string ContentId,
        string Title,
        string Author,
        DateTime CreatedAt);
}
