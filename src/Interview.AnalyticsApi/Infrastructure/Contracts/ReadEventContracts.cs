// Mirror of ReadsApi integration event.
// The namespace and class name MUST match the publisher exactly so that MassTransit's
// message type URN header (urn:message:Namespace:ClassName) is identical on both sides.
// Without this match, received messages are moved to the _skipped queue.
namespace Interview.ReadsApi.Application.IntegrationEvents
{
    public sealed record ReadEventCreatedIntegrationEvent(
        string ReadEventId,
        string ContentId,
        string UserName,
        DateTime ReadDateTime);
}
