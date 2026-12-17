using System.Globalization;
using HostelManagement.Core.Services;

namespace HostelManagement.Presentation.ViewModels;

/// <summary>
/// Turns text-box input into numbers with friendly errors. The 2018 forms used
/// int.Parse directly and showed "Oops! Something went wrong" for any typo.
/// </summary>
internal static class Parse
{
    public static int WholeNumber(string text, string field) =>
        int.TryParse(text.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out var value)
            ? value
            : throw new HostelRuleException($"{field} must be a whole number.");

    public static decimal Money(string text, string field)
    {
        var cleaned = text.Trim().TrimStart('₹').Trim();
        return decimal.TryParse(cleaned, NumberStyles.Number, CultureInfo.CurrentCulture, out var value)
            ? value
            : throw new HostelRuleException($"{field} must be an amount in rupees, like 4500.");
    }

    public static string Money(decimal value) => value.ToString("0.##", CultureInfo.CurrentCulture);
}
