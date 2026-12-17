using Avalonia.Controls;
using Avalonia.Interactivity;

namespace HostelManagement.Mac.Views;

/// <summary>Small modal window for a yes/no question.</summary>
public partial class ConfirmWindow : Window
{
    public ConfirmWindow()
    {
        InitializeComponent();
    }

    public ConfirmWindow(string title, string message, string actionLabel)
        : this()
    {
        Title = title;
        HeadingText.Text = title;
        MessageText.Text = message;
        ActionButton.Content = actionLabel;
    }

    private void OnConfirm(object? sender, RoutedEventArgs e) => Close(true);

    private void OnCancel(object? sender, RoutedEventArgs e) => Close(false);
}
