namespace Interview.ReadsApi.Application.DTOs
{
    public sealed record ReadEventDto(
        string Id,
        string ContentId,
        string UserName,
        DateTime ReadDateTime);
}
