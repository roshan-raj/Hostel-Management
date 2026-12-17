using HostelManagement.Presentation.Services;

namespace HostelManagement.Presentation.Tests;

/// <summary>Answers every confirmation with a fixed choice and counts the questions.</summary>
internal sealed class FakeDialogs(bool answer) : IDialogService
{
    public int Asked { get; private set; }

    public Task<bool> ConfirmAsync(string title, string message, string actionLabel)
    {
        Asked++;
        return Task.FromResult(answer);
    }
}
