namespace HostelManagement.Core.Services;

/// <summary>Builds safe LIKE patterns for the search boxes.</summary>
internal static class Search
{
    public const string EscapeCharacter = "\\";

    /// <summary>
    /// Turns what the user typed into a "contains" pattern. The LIKE wildcards
    /// % and _ are escaped so they match literally. The value is still sent as
    /// a query parameter by EF Core, never pasted into the SQL text.
    /// </summary>
    public static string ContainsPattern(string term) =>
        "%" + term.Trim()
            .Replace(EscapeCharacter, EscapeCharacter + EscapeCharacter, StringComparison.Ordinal)
            .Replace("%", EscapeCharacter + "%", StringComparison.Ordinal)
            .Replace("_", EscapeCharacter + "_", StringComparison.Ordinal) + "%";
}
