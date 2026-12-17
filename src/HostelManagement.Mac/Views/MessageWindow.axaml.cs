using Avalonia.Controls;
using Avalonia.Interactivity;

namespace HostelManagement.Mac.Views;

/// <summary>Shows a message with an OK button.</summary>
public partial class MessageWindow : Window
{
    public MessageWindow()
    {
        InitializeComponent();
    }

    public MessageWindow(string title, string message)
        : this()
    {
        Title = title;
        MessageText.Text = message;
    }

    private void OnOk(object? sender, RoutedEventArgs e) => Close();
}
