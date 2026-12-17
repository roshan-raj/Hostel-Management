namespace HostelManagement.Presentation.Services;

/// <summary>Pop-up questions, behind an interface so view models don't touch windows directly.</summary>
/// <remarks>
/// Asynchronous because Avalonia (the Mac app) has no blocking message box: its
/// dialogs are awaited. The WPF version simply wraps <c>MessageBox.Show</c>.
/// </remarks>
public interface IDialogService
{
    /// <summary>Asks a yes/no question; true means the user chose the action.</summary>
    Task<bool> ConfirmAsync(string title, string message, string actionLabel);
}
