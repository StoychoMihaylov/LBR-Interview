namespace Interview.Analytics.Domain.Entities
{
    using Interview.Analytics.Domain.ValueObjects;

    /// <summary>
    /// Denormalised projection aggregate: one document per contentId, with embedded reads array.
    /// Maintained by MassTransit consumers in Infrastructure.
    /// </summary>
    public sealed class ContentAnalyticsProjection
    {
        private readonly List<AnalyticsReadEvent> reads = new();

        public ContentId ContentId { get; private set; } = default!;
        public string Title { get; private set; } = string.Empty;
        public string Author { get; private set; } = string.Empty;
        public DateTime ContentCreatedAt { get; private set; }
        public int ReadCount { get; private set; }
        public IReadOnlyList<AnalyticsReadEvent> Reads => this.reads.AsReadOnly();

        private ContentAnalyticsProjection() { }

        public static ContentAnalyticsProjection Create(string contentId, string title, string author, DateTime createdAt) =>
            new()
            {
                ContentId = ContentId.Create(contentId),
                Title = title,
                Author = author,
                ContentCreatedAt = createdAt,
                ReadCount = 0,
            };

        public void UpdateContentInfo(string title)
        {
            this.Title = title;
        }

        public void AddRead(string readEventId, string userName, DateTime readDateTime)
        {
            if (this.reads.Any(r => r.ReadEventId == readEventId))
            {
                return; // idempotent
            }

            this.reads.Add(AnalyticsReadEvent.Create(readEventId, userName, readDateTime));
            this.ReadCount = this.reads.Count;
        }

        /// <summary>Reconstruct from persistence without raising domain events.</summary>
        /// <summary>Reconstruct from persistence without raising domain events.</summary>
        public static ContentAnalyticsProjection Restore(
            string contentId,
            string title,
            string author,
            DateTime contentCreatedAt,
            int readCount,
            IEnumerable<AnalyticsReadEvent> reads)
        {
            var projection = new ContentAnalyticsProjection
            {
                ContentId = ContentId.Create(contentId),
                Title = title,
                Author = author,
                ContentCreatedAt = contentCreatedAt,
                ReadCount = readCount,
            };

            projection.reads.AddRange(reads);
            return projection;
        }
    }
}
