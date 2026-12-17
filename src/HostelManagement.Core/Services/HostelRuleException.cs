namespace HostelManagement.Core.Services;

/// <summary>
/// Thrown when a request breaks a business rule or fails validation, e.g. adding a
/// student to a full room. The message is written for the person using the app
/// and is safe to show as-is (unlike the raw exception text the 2018 app showed).
/// </summary>
public sealed class HostelRuleException : Exception
{
    public HostelRuleException(string message) : base(message) { }

    public HostelRuleException() { }

    public HostelRuleException(string message, Exception innerException) : base(message, innerException) { }
}
