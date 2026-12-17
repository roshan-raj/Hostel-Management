using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using HostelManagement.Mac.Views;
using HostelManagement.Presentation.Services;

namespace HostelManagement.Mac.Services;

/// <inheritdoc />
public sealed class DialogService : IDialogService
{
    public async Task<bool> ConfirmAsync(string title, string message, string actionLabel)
    {
        var windows = (Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.Windows;
        // Prefer the window the user is looking at; fall back to any open window.
        var owner = windows?.FirstOrDefault(w => w.IsActive) ?? (windows is { Count: > 0 } ? windows[0] : null);
        if (owner is null)
        {
            return false;
        }

        var dialog = new ConfirmWindow(title, message, actionLabel);
        return await dialog.ShowDialog<bool>(owner);
    }
}
