using System.Net.Mail;
using System.Text.RegularExpressions;

namespace HostelManagement.Core.Services;

/// <summary>
/// Small input checks shared by the services. Each one throws a
/// <see cref="HostelRuleException"/> with a message for the user.
/// </summary>
/// <remarks>
/// The 2018 forms joined their "is this filled in?" checks with || instead of &amp;&amp;,
/// so a form with one field filled in was accepted. Every field is checked on
/// its own here, in the core, so any front end gets the same rules.
/// </remarks>
internal static partial class Check
{
    public static string Required(string? value, string field, int maxLength)
    {
        var trimmed = value?.Trim() ?? "";
        if (trimmed.Length == 0)
        {
            throw new HostelRuleException($"{field} is required.");
        }

        if (trimmed.Length > maxLength)
        {
            throw new HostelRuleException($"{field} can be at most {maxLength} characters.");
        }

        return trimmed;
    }

    public static string Optional(string? value, string field, int maxLength)
    {
        var trimmed = value?.Trim() ?? "";
        return trimmed.Length > maxLength
            ? throw new HostelRuleException($"{field} can be at most {maxLength} characters.")
            : trimmed;
    }

    public static int AtLeast(int value, int minimum, string field) =>
        value < minimum ? throw new HostelRuleException($"{field} must be at least {minimum}.") : value;

    public static decimal NotNegative(decimal value, string field) =>
        value < 0 ? throw new HostelRuleException($"{field} can't be negative.") : value;

    public static string Email(string? value)
    {
        var email = Required(value, "Email", 254);
        return MailAddress.TryCreate(email, out var parsed) && parsed.Address == email
            ? email
            : throw new HostelRuleException("Email doesn't look like a valid address.");
    }

    public static string Phone(string? value)
    {
        var phone = Required(value, "Phone", 20);
        return PhonePattern().IsMatch(phone)
            ? phone
            : throw new HostelRuleException("Phone can only contain digits, spaces, '+' and '-' (at least 7 digits).");
    }

    // Digits with optional leading +, spaces and dashes; at least 7 digits overall.
    [GeneratedRegex(@"^\+?(?:[\s-]*\d){7,15}[\s-]*$")]
    private static partial Regex PhonePattern();
}
