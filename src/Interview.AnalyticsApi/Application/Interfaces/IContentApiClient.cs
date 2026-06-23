namespace Interview.Analytics.Application.Interfaces
{
    using Interview.Analytics.Application.DTOs;

    public interface IContentApiClient
    {
        Task<IReadOnlyList<ContentItemProxyDto>> GetAllContentAsync(CancellationToken cancellationToken = default);
    }
}
