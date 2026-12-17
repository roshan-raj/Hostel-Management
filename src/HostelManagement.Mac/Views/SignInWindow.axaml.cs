using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using HostelManagement.Core.Services;
using HostelManagement.Presentation.ViewModels;

namespace HostelManagement.Mac.Views;

/// <summary>
/// Sign-in / first-run setup window. Code-behind only passes the password boxes to
/// the view model and opens the main window.
/// </summary>
public partial class SignInWindow : Window
{
    public SignInWindow()
    {
        InitializeComponent();
    }

    private SignInViewModel ViewModel => (SignInViewModel)DataContext!;

    protected override async void OnOpened(EventArgs e)
    {
        base.OnOpened(e);
        ViewModel.SignedIn += OnSignedIn;
        await ViewModel.InitializeAsync();
        UsernameBox.Focus();
    }

    private async void OnSubmit(object? sender, RoutedEventArgs e) =>
        await ViewModel.SubmitAsync(PasswordBox.Text ?? "", ConfirmBox.Text ?? "");

    private void OnSignedIn(object? sender, SignedInUser user)
    {
        ViewModel.SignedIn -= OnSignedIn;
        PasswordBox.Text = "";
        ConfirmBox.Text = "";
        ((App)Application.Current!).Navigator.ShowMain(user, closing: this);
    }
}
