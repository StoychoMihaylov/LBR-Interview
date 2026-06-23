namespace Interview.ReadsApi.Application.IntegrationEvents
{
    public sealed record ReadEventCreatedIntegrationEvent(
        string ReadEventId,
        string ContentId,
        string UserName,
        DateTime ReadDateTime);
}
