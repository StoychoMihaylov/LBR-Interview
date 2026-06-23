namespace Interview.ContentApi.Domain.Repositories
{
    using Interview.ContentApi.Domain.Entities;
    using Interview.ContentApi.Domain.ValueObjects;

    public interface IContentItemRepository
    {
        Task<ContentItem?> GetByIdAsync(ContentId id, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<ContentItem>> GetAllAsync(CancellationToken cancellationToken = default);
        Task AddAsync(ContentItem item, CancellationToken cancellationToken = default);
        Task UpdateAsync(ContentItem item, CancellationToken cancellationToken = default);
    }
}
