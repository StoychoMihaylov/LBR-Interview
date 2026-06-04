namespace Interview.ReadsApi.Domain.Entities
{
    using Interview.ReadsApi.Domain.Events;
    using Interview.ReadsApi.Domain.ValueObjects;

    public sealed class ReadEvent
    {
        private readonly List<object> domainEvents = new();

        public string Id { get; private set; } = string.Empty;
        public ContentId ContentId { get; private set; } = default!;
        public UserName UserName { get; private set; } = default!;
        public DateTime ReadDateTime { get; private set; }

        private ReadEvent() { }

        public static ReadEvent Create(string contentId, string userName)
        {
            var readEvent = new ReadEvent
            {
                Id = Guid.NewGuid().ToString(),
                ContentId = ContentId.Create(contentId),
                UserName = UserName.Create(userName),
                ReadDateTime = DateTime.UtcNow,
            };

            readEvent.domainEvents.Add(new ReadEventCreatedDomainEvent(
                readEvent.Id,
                readEvent.ContentId.Value,
                readEvent.UserName.Value,
                readEvent.ReadDateTime));

            return readEvent;
        }

        public IReadOnlyList<object> GetDomainEvents() => this.domainEvents.AsReadOnly();

        public void ClearDomainEvents() => this.domainEvents.Clear();

        /// <summary>Reconstruct from persistence without raising domain events.</summary>
        public static ReadEvent Restore(string id, string contentId, string userName, DateTime readDateTime) =>
            new()
            {
                Id = id,
                ContentId = ContentId.Create(contentId),
                UserName = UserName.Create(userName),
                ReadDateTime = readDateTime,
            };

        /// <summary>Create a seeded event with a specific timestamp (raises domain event).</summary>
        public static ReadEvent RestoreWithTime(string contentId, string userName, DateTime readDateTime)
        {
            var readEvent = new ReadEvent
            {
                Id = Guid.NewGuid().ToString(),
                ContentId = ContentId.Create(contentId),
                UserName = UserName.Create(userName),
                ReadDateTime = readDateTime,
            };

            readEvent.domainEvents.Add(new ReadEventCreatedDomainEvent(
                readEvent.Id,
                readEvent.ContentId.Value,
                readEvent.UserName.Value,
                readEvent.ReadDateTime));

            return readEvent;
        }
    }
}
