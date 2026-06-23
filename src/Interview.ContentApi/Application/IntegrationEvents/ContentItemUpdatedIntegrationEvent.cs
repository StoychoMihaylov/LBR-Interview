namespace Interview.ContentApi.Application.IntegrationEvents
{
    public sealed record ContentItemUpdatedIntegrationEvent(
        string ContentId,
        string Title,
        DateTime UpdatedAt);
}
