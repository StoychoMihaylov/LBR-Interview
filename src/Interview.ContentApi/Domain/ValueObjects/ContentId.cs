namespace Interview.ContentApi.Domain.ValueObjects
{
    public sealed record ContentId
    {
        public string Value { get; }

        private ContentId(string value) => this.Value = value;

        public static ContentId Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("ContentId cannot be null or empty.", nameof(value));
            }

            return new ContentId(value.Trim());
        }

        public override string ToString() => this.Value;
    }
}
