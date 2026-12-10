namespace pasteBin.Models
{
    /// <summary>How long a paste is kept. The keys are what the client sends.</summary>
    public static class Expiration
    {
        public const string Default = "hour";

        public static readonly IReadOnlyList<(string Key, string Label)> Options =
        [
            ("hour", "1 hour"),
            ("day", "1 day"),
            ("week", "1 week"),
            ("month", "1 month"),
            ("year", "1 year"),
        ];

        /// <summary>The moment a paste created at <paramref name="from"/> expires, or null for an unknown key.</summary>
        public static DateTime? ExpiresAt(string key, DateTime from) => key switch
        {
            "hour" => from.AddHours(1),
            "day" => from.AddDays(1),
            "week" => from.AddDays(7),
            "month" => from.AddMonths(1),
            "year" => from.AddYears(1),
            _ => null,
        };
    }
}
