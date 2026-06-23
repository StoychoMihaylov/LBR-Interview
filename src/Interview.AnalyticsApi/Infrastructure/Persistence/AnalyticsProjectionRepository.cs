namespace Interview.Analytics.Infrastructure.Persistence
{
    using Interview.Analytics.Domain.Entities;
    using Interview.Analytics.Domain.Repositories;
    using MongoDB.Bson;
    using MongoDB.Bson.Serialization.Attributes;
    using MongoDB.Driver;

    public sealed class AnalyticsProjectionRepository : IAnalyticsProjectionRepository
    {
        private readonly IMongoCollection<ProjectionDocument> collection;

        public AnalyticsProjectionRepository(IMongoDatabase database)
        {
            this.collection = database.GetCollection<ProjectionDocument>("analytics_projections");
        }

        public async Task<ContentAnalyticsProjection?> GetByContentIdAsync(
            string contentId,
            CancellationToken cancellationToken = default)
        {
            var filter = Builders<ProjectionDocument>.Filter.Eq(d => d.ContentId, contentId);
            var doc = await this.collection.Find(filter).FirstOrDefaultAsync(cancellationToken);
            return doc is null ? null : MapToDomain(doc);
        }

        public async Task<IReadOnlyList<ContentAnalyticsProjection>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            var docs = await this.collection.Find(FilterDefinition<ProjectionDocument>.Empty)
                .ToListAsync(cancellationToken);
            return docs.Select(MapToDomain).ToList();
        }

        public async Task UpsertAsync(ContentAnalyticsProjection projection, CancellationToken cancellationToken = default)
        {
            var filter = Builders<ProjectionDocument>.Filter.Eq(d => d.ContentId, projection.ContentId.Value);
            var doc = MapToDocument(projection);
            var options = new ReplaceOptions { IsUpsert = true };
            await this.collection.ReplaceOneAsync(filter, doc, options, cancellationToken);
        }

        public async Task<IReadOnlyList<MostReadResult>> GetMostReadAsync(
            int topN,
            string? userName,
            CancellationToken cancellationToken = default)
        {
            var stages = new List<BsonDocument>();

            if (!string.IsNullOrWhiteSpace(userName))
            {
                // Only count reads by this user; unwind then re-group
                stages.Add(new BsonDocument("$unwind", "$reads"));
                stages.Add(new BsonDocument("$match", new BsonDocument("reads.userName", userName)));
                stages.Add(new BsonDocument("$group", new BsonDocument
                {
                    { "_id", "$_id" },
                    { "title", new BsonDocument("$first", "$title") },
                    { "readCount", new BsonDocument("$sum", 1) },
                }));
                stages.Add(new BsonDocument("$sort", new BsonDocument("readCount", -1)));
                stages.Add(new BsonDocument("$limit", topN));
                stages.Add(new BsonDocument("$project", new BsonDocument
                {
                    { "_id", 0 },
                    { "contentId", "$_id" },
                    { "title", 1 },
                    { "readCount", 1 },
                }));
            }
            else
            {
                stages.Add(new BsonDocument("$sort", new BsonDocument("readCount", -1)));
                stages.Add(new BsonDocument("$limit", topN));
                stages.Add(new BsonDocument("$project", new BsonDocument
                {
                    { "_id", 0 },
                    { "contentId", "$_id" },
                    { "title", "$title" },
                    { "readCount", "$readCount" },
                }));
            }

            var results = await this.collection
                .Aggregate<BsonDocument>(stages, cancellationToken: cancellationToken)
                .ToListAsync(cancellationToken);

            return results
                .Select(d => new MostReadResult(
                    d["contentId"].AsString,
                    d["title"].AsString,
                    d["readCount"].AsInt32))
                .ToList();
        }

        public async Task<IReadOnlyList<ReadsOverTimeResult>> GetReadsOverTimeAsync(
            DateTime from,
            DateTime to,
            string? contentId,
            string? userName,
            CancellationToken cancellationToken = default)
        {
            var stages = new List<BsonDocument>();

            if (!string.IsNullOrWhiteSpace(contentId))
            {
                stages.Add(new BsonDocument("$match", new BsonDocument("_id", contentId)));
            }

            stages.Add(new BsonDocument("$unwind", "$reads"));

            var matchExpr = new BsonDocument
            {
                { "reads.readDateTime", new BsonDocument { { "$gte", from }, { "$lte", to } } },
            };

            if (!string.IsNullOrWhiteSpace(userName))
            {
                matchExpr.Add("reads.userName", userName);
            }

            stages.Add(new BsonDocument("$match", matchExpr));

            stages.Add(new BsonDocument("$group", new BsonDocument
            {
                {
                    "_id", new BsonDocument("$dateTrunc", new BsonDocument
                    {
                        { "date", "$reads.readDateTime" },
                        { "unit", "day" },
                    })
                },
                { "readCount", new BsonDocument("$sum", 1) },
            }));

            stages.Add(new BsonDocument("$sort", new BsonDocument("_id", 1)));
            stages.Add(new BsonDocument("$project", new BsonDocument
            {
                { "_id", 0 },
                { "date", "$_id" },
                { "readCount", 1 },
            }));

            var results = await this.collection
                .Aggregate<BsonDocument>(stages, cancellationToken: cancellationToken)
                .ToListAsync(cancellationToken);

            return results
                .Select(d => new ReadsOverTimeResult(d["date"].ToUniversalTime(), d["readCount"].AsInt32))
                .ToList();
        }

        public async Task<IReadOnlyList<MostActiveReaderResult>> GetMostActiveReadersAsync(
            int topN,
            string? contentId,
            CancellationToken cancellationToken = default)
        {
            var stages = new List<BsonDocument>();

            if (!string.IsNullOrWhiteSpace(contentId))
            {
                stages.Add(new BsonDocument("$match", new BsonDocument("_id", contentId)));
            }

            stages.Add(new BsonDocument("$unwind", "$reads"));
            stages.Add(new BsonDocument("$group", new BsonDocument
            {
                { "_id", "$reads.userName" },
                { "readCount", new BsonDocument("$sum", 1) },
            }));
            stages.Add(new BsonDocument("$sort", new BsonDocument("readCount", -1)));
            stages.Add(new BsonDocument("$limit", topN));
            stages.Add(new BsonDocument("$project", new BsonDocument
            {
                { "_id", 0 },
                { "userName", "$_id" },
                { "readCount", 1 },
            }));

            var results = await this.collection
                .Aggregate<BsonDocument>(stages, cancellationToken: cancellationToken)
                .ToListAsync(cancellationToken);

            return results
                .Select(d => new MostActiveReaderResult(d["userName"].AsString, d["readCount"].AsInt32))
                .ToList();
        }

        public static async Task EnsureIndexesAsync(IMongoCollection<ProjectionDocument> col)
        {
            var indexModels = new[]
            {
                new CreateIndexModel<ProjectionDocument>(
                    Builders<ProjectionDocument>.IndexKeys.Ascending(d => d.ContentId),
                    new CreateIndexOptions { Unique = true }),
                new CreateIndexModel<ProjectionDocument>(
                    Builders<ProjectionDocument>.IndexKeys.Descending(d => d.ReadCount)),
            };

            await col.Indexes.CreateManyAsync(indexModels);
        }

        private static ContentAnalyticsProjection MapToDomain(ProjectionDocument doc) =>
            ContentAnalyticsProjection.Restore(
                doc.ContentId,
                doc.Title,
                doc.Author,
                doc.ContentCreatedAt,
                doc.ReadCount,
                doc.Reads.Select(r => AnalyticsReadEvent.Create(r.ReadEventId, r.UserName, r.ReadDateTime)));

        private static ProjectionDocument MapToDocument(ContentAnalyticsProjection p) => new()
        {
            ContentId = p.ContentId.Value,
            Title = p.Title,
            Author = p.Author,
            ContentCreatedAt = p.ContentCreatedAt,
            ReadCount = p.ReadCount,
            Reads = p.Reads.Select(r => new ReadEmbedDocument
            {
                ReadEventId = r.ReadEventId,
                UserName = r.UserName,
                ReadDateTime = r.ReadDateTime,
            }).ToList(),
        };
    }

    public sealed class ProjectionDocument
    {
        [BsonId]
        [BsonRepresentation(BsonType.String)]
        public string ContentId { get; set; } = string.Empty;

        [BsonElement("title")]
        public string Title { get; set; } = string.Empty;

        [BsonElement("author")]
        public string Author { get; set; } = string.Empty;

        [BsonElement("contentCreatedAt")]
        public DateTime ContentCreatedAt { get; set; }

        [BsonElement("readCount")]
        public int ReadCount { get; set; }

        [BsonElement("reads")]
        public List<ReadEmbedDocument> Reads { get; set; } = new();
    }

    public sealed class ReadEmbedDocument
    {
        [BsonElement("readEventId")]
        public string ReadEventId { get; set; } = string.Empty;

        [BsonElement("userName")]
        public string UserName { get; set; } = string.Empty;

        [BsonElement("readDateTime")]
        public DateTime ReadDateTime { get; set; }
    }
}
