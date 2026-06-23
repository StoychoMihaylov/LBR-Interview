namespace Interview.ContentApi.Domain.Entities
{
    using Interview.ContentApi.Domain.Events;
    using Interview.ContentApi.Domain.ValueObjects;

    public sealed class ContentItem
    {
        private readonly List<object> domainEvents = new();

        public ContentId Id { get; private set; }
        public string Title { get; private set; }
        public string Body { get; private set; }
        public string Author { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }

        private ContentItem() { }

        public static ContentItem Create(string id, string title, string body, string author)
            => Create(id, title, body, author, DateTime.UtcNow);

        public static ContentItem Create(string id, string title, string body, string author, DateTime createdAt)
        {
            var item = new ContentItem
            {
                Id = ContentId.Create(id),
                Title = title,
                Body = body,
                Author = author,
                CreatedAt = createdAt,
            };

            item.domainEvents.Add(new ContentItemCreatedDomainEvent(item.Id.Value, item.Title, item.Author, item.CreatedAt));
            return item;
        }

        public void Update(string title, string body)
        {
            this.Title = title;
            this.Body = body;
            this.UpdatedAt = DateTime.UtcNow;

            this.domainEvents.Add(new ContentItemUpdatedDomainEvent(this.Id.Value, this.Title, this.UpdatedAt.Value));
        }

        public IReadOnlyList<object> GetDomainEvents() => this.domainEvents.AsReadOnly();

        public void ClearDomainEvents() => this.domainEvents.Clear();

        /// <summary>Reconstruct from persistence without raising domain events.</summary>
        public static ContentItem Restore(string id, string title, string body, string author, DateTime createdAt, DateTime? updatedAt) =>
            new()
            {
                Id = ContentId.Create(id),
                Title = title,
                Body = body,
                Author = author,
                CreatedAt = createdAt,
                UpdatedAt = updatedAt,
            };
    }
}
