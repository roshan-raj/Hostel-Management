using System.Windows;

namespace HostelManagement.Wpf.Services;

/// <inheritdoc />
public sealed class DialogService : IDialogService
{
    public bool Confirm(string title, string message, string actionLabel)
    {
        var owner = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive)
            ?? Application.Current.MainWindow;
        var answer = MessageBox.Show(
            owner,
            $"{message}\n\nChoose Yes to {actionLabel.ToLowerInvariant()}.",
            title,
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning,
            MessageBoxResult.No);
        return answer == MessageBoxResult.Yes;
    }
}
