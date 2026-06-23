namespace Interview.Analytics.Domain.Repositories
{
    using Interview.Analytics.Domain.Entities;

    public interface IAnalyticsProjectionRepository
    {
        Task<ContentAnalyticsProjection?> GetByContentIdAsync(string contentId, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<ContentAnalyticsProjection>> GetAllAsync(CancellationToken cancellationToken = default);
        Task UpsertAsync(ContentAnalyticsProjection projection, CancellationToken cancellationToken = default);

        /// <summary>Top N most-read content items (for dashboard query).</summary>
        Task<IReadOnlyList<MostReadResult>> GetMostReadAsync(int topN, string? userName, CancellationToken cancellationToken = default);

        /// <summary>Reads grouped by day within a date range (for dashboard query).</summary>
        Task<IReadOnlyList<ReadsOverTimeResult>> GetReadsOverTimeAsync(DateTime from, DateTime to, string? contentId, string? userName, CancellationToken cancellationToken = default);

        /// <summary>Top N most active readers (for dashboard query).</summary>
        Task<IReadOnlyList<MostActiveReaderResult>> GetMostActiveReadersAsync(int topN, string? contentId, CancellationToken cancellationToken = default);
    }

    public sealed record MostReadResult(string ContentId, string Title, int ReadCount);
    public sealed record ReadsOverTimeResult(DateTime Date, int ReadCount);
    public sealed record MostActiveReaderResult(string UserName, int ReadCount);
}
