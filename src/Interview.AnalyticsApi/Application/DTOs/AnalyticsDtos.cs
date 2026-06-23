namespace Interview.Analytics.Application.DTOs
{
    public sealed record MostReadContentDto(string ContentId, string Title, int ReadCount);
    public sealed record ReadsOverTimeDto(DateTime Date, int ReadCount);
    public sealed record MostActiveReaderDto(string UserName, int ReadCount);
}
