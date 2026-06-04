namespace Interview.Analytics.Application.Interfaces
{
    using Interview.Analytics.Application.DTOs;

    public interface IReadsApiClient
    {
        Task<IReadOnlyList<ReadEventProxyDto>> GetAllReadsAsync(CancellationToken cancellationToken = default);
    }
}
