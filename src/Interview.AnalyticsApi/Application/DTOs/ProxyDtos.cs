namespace Interview.Analytics.Application.DTOs
{
    // Proxy DTOs — mirror the shapes returned by ContentApi and ReadsApi
    public sealed record ContentItemProxyDto(
        string Id,
        string Title,
        string Body,
        string Author,
        DateTime CreatedAt,
        DateTime? UpdatedAt);

    public sealed record ReadEventProxyDto(
        string Id,
        string ContentId,
        string UserName,
        DateTime ReadDateTime);
}
