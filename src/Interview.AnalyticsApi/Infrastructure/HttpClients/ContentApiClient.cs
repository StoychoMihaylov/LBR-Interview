namespace Interview.Analytics.Infrastructure.HttpClients
{
    using System.Net.Http.Json;
    using System.Text.Json;
    using Interview.Analytics.Application.DTOs;
    using Interview.Analytics.Application.Interfaces;

    public sealed class ContentApiClient : IContentApiClient
    {
        private readonly HttpClient httpClient;

        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

        public ContentApiClient(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public async Task<IReadOnlyList<ContentItemProxyDto>> GetAllContentAsync(CancellationToken cancellationToken = default)
        {
            var response = await this.httpClient.GetAsync("/api/content", cancellationToken);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<List<ContentItemProxyDto>>(JsonOptions, cancellationToken);
            return result ?? [];
        }
    }
}
