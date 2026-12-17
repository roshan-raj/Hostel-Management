namespace HostelManagement.Wpf.Services;

/// <summary>Pop-up questions, behind an interface so view models don't touch windows directly.</summary>
public interface IDialogService
{
    /// <summary>Asks a yes/no question; true means the user chose the action.</summary>
    bool Confirm(string title, string message, string actionLabel);
}
