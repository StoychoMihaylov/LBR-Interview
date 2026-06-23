namespace Interview.ReadsApi.Domain.ValueObjects
{
    public sealed record UserName
    {
        public string Value { get; }

        private UserName(string value) => this.Value = value;

        public static UserName Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("UserName cannot be null or empty.", nameof(value));
            }

            return new UserName(value.Trim());
        }

        public override string ToString() => this.Value;
    }
}
