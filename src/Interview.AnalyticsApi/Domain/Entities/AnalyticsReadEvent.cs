namespace Interview.Analytics.Domain.Entities
{
    /// <summary>Embedded read event stored inside the ContentAnalyticsProjection document.</summary>
    public sealed class AnalyticsReadEvent
    {
        public string ReadEventId { get; private set; } = string.Empty;
        public string UserName { get; private set; } = string.Empty;
        public DateTime ReadDateTime { get; private set; }

        private AnalyticsReadEvent() { }

        public static AnalyticsReadEvent Create(string readEventId, string userName, DateTime readDateTime) =>
            new()
            {
                ReadEventId = readEventId,
                UserName = userName,
                ReadDateTime = readDateTime,
            };
    }
}
