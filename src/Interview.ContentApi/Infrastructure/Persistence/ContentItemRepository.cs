namespace Interview.ContentApi.Infrastructure.Persistence
{
    using Interview.ContentApi.Domain.Entities;
    using Interview.ContentApi.Domain.Repositories;
    using Interview.ContentApi.Domain.ValueObjects;
    using MongoDB.Bson;
    using MongoDB.Bson.Serialization.Attributes;
    using MongoDB.Driver;

    public sealed class ContentItemRepository : IContentItemRepository
    {
        private readonly IMongoCollection<ContentItemDocument> collection;

        public ContentItemRepository(IMongoDatabase database)
        {
            this.collection = database.GetCollection<ContentItemDocument>("content_items");
        }

        public async Task<ContentItem?> GetByIdAsync(ContentId id, CancellationToken cancellationToken = default)
        {
            var filter = Builders<ContentItemDocument>.Filter.Eq(d => d.Id, id.Value);
            var doc = await this.collection.Find(filter).FirstOrDefaultAsync(cancellationToken);
            return doc is null ? null : MapToDomain(doc);
        }

        public async Task<IReadOnlyList<ContentItem>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var docs = await this.collection.Find(FilterDefinition<ContentItemDocument>.Empty)
                .ToListAsync(cancellationToken);
            return docs.Select(MapToDomain).ToList();
        }

        public async Task AddAsync(ContentItem item, CancellationToken cancellationToken = default)
        {
            var doc = MapToDocument(item);
            await this.collection.InsertOneAsync(doc, cancellationToken: cancellationToken);
        }

        public async Task UpdateAsync(ContentItem item, CancellationToken cancellationToken = default)
        {
            var filter = Builders<ContentItemDocument>.Filter.Eq(d => d.Id, item.Id.Value);
            var doc = MapToDocument(item);
            await this.collection.ReplaceOneAsync(filter, doc, cancellationToken: cancellationToken);
        }

        public static async Task EnsureIndexesAsync(IMongoCollection<ContentItemDocument> col)
        {
            var indexKeys = Builders<ContentItemDocument>.IndexKeys.Ascending(d => d.Id);
            await col.Indexes.CreateOneAsync(
                new CreateIndexModel<ContentItemDocument>(indexKeys, new CreateIndexOptions { Unique = true }),
                cancellationToken: default);
        }

        private static ContentItem MapToDomain(ContentItemDocument doc) =>
            ContentItem.Restore(doc.Id, doc.Title, doc.Body, doc.Author, doc.CreatedAt, doc.UpdatedAt);

        private static ContentItemDocument MapToDocument(ContentItem item) => new()
        {
            Id = item.Id.Value,
            Title = item.Title,
            Body = item.Body,
            Author = item.Author,
            CreatedAt = item.CreatedAt,
            UpdatedAt = item.UpdatedAt,
        };
    }

    public sealed class ContentItemDocument
    {
        [BsonId]
        [BsonRepresentation(BsonType.String)]
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
