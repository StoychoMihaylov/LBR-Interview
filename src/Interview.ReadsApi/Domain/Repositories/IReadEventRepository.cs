namespace Interview.ReadsApi.Domain.Repositories
{
    using Interview.ReadsApi.Domain.Entities;

    public interface IReadEventRepository
    {
        Task<IReadOnlyList<ReadEvent>> GetAllAsync(CancellationToken cancellationToken = default);
        Task AddAsync(ReadEvent readEvent, CancellationToken cancellationToken = default);
    }
}
