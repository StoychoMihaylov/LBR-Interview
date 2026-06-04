namespace Interview.Analytics.Infrastructure.HttpClients
{
    using System.Net.Http.Json;
    using System.Text.Json;
    using Interview.Analytics.Application.DTOs;
    using Interview.Analytics.Application.Interfaces;

    public sealed class ReadsApiClient : IReadsApiClient
    {
        private readonly HttpClient httpClient;

        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

        public ReadsApiClient(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public async Task<IReadOnlyList<ReadEventProxyDto>> GetAllReadsAsync(CancellationToken cancellationToken = default)
        {
            var response = await this.httpClient.GetAsync("/api/reads", cancellationToken);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<List<ReadEventProxyDto>>(JsonOptions, cancellationToken);
            return result ?? [];
        }
    }
}
