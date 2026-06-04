// Mirror of ContentApi integration events.
// The namespace and class names MUST match the publisher exactly so that MassTransit's
// message type URN header (urn:message:Namespace:ClassName) is identical on both sides.
// Without this match, received messages are moved to the _skipped queue.
namespace Interview.ContentApi.Application.IntegrationEvents
{
    public sealed record ContentItemCreatedIntegrationEvent(
        string ContentId,
        string Title,
        string Author,
        DateTime CreatedAt);

    public sealed record ContentItemUpdatedIntegrationEvent(
        string ContentId,
        string Title,
        DateTime UpdatedAt);
}
