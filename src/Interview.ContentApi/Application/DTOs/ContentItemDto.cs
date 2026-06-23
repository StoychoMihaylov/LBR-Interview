namespace Interview.ContentApi.Application.DTOs
{
    public sealed record ContentItemDto(
        string Id,
        string Title,
        string Body,
        string Author,
        DateTime CreatedAt,
        DateTime? UpdatedAt);
}
