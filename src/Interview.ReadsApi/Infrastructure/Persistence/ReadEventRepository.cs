namespace Interview.ReadsApi.Infrastructure.Persistence
{
    using Interview.ReadsApi.Domain.Entities;
    using Interview.ReadsApi.Domain.Repositories;
    using MongoDB.Bson;
    using MongoDB.Bson.Serialization.Attributes;
    using MongoDB.Driver;

    public sealed class ReadEventRepository : IReadEventRepository
    {
        private readonly IMongoCollection<ReadEventDocument> collection;

        public ReadEventRepository(IMongoDatabase database)
        {
            this.collection = database.GetCollection<ReadEventDocument>("read_events");
        }

        public async Task<IReadOnlyList<ReadEvent>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var docs = await this.collection.Find(FilterDefinition<ReadEventDocument>.Empty)
                .ToListAsync(cancellationToken);
            return docs.Select(MapToDomain).ToList();
        }

        public async Task AddAsync(ReadEvent readEvent, CancellationToken cancellationToken = default)
        {
            var doc = MapToDocument(readEvent);
            await this.collection.InsertOneAsync(doc, cancellationToken: cancellationToken);
        }

        private static ReadEvent MapToDomain(ReadEventDocument doc) =>
            ReadEvent.Restore(doc.Id, doc.ContentId, doc.UserName, doc.ReadDateTime);

        private static ReadEventDocument MapToDocument(ReadEvent e) => new()
        {
            Id = e.Id,
            ContentId = e.ContentId.Value,
            UserName = e.UserName.Value,
            ReadDateTime = e.ReadDateTime,
        };
    }

    public sealed class ReadEventDocument
    {
        [BsonId]
        [BsonRepresentation(BsonType.String)]
        public string Id { get; set; } = string.Empty;
        public string ContentId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public DateTime ReadDateTime { get; set; }
    }
}
