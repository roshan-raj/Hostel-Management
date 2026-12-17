using System.Windows;
using HostelManagement.Core.Services;
using HostelManagement.Wpf.Services;
using HostelManagement.Presentation.ViewModels;

namespace HostelManagement.Wpf.Views;

/// <summary>
/// Sign-in / first-run setup window. Code-behind only passes the password boxes to
/// the view model (PasswordBox can't be data-bound) and opens the main window.
/// </summary>
public partial class SignInWindow : Window
{
    public SignInWindow()
    {
        InitializeComponent();
    }

    private SignInViewModel ViewModel => (SignInViewModel)DataContext;

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        ViewModel.SignedIn += OnSignedIn;
        await ViewModel.InitializeAsync();
        UsernameBox.Focus();
    }

    private async void OnSubmit(object sender, RoutedEventArgs e) =>
        await ViewModel.SubmitAsync(PasswordBox.Password, ConfirmBox.Password);

    private void OnSignedIn(object? sender, SignedInUser user)
    {
        ViewModel.SignedIn -= OnSignedIn;
        PasswordBox.Clear();
        ConfirmBox.Clear();
        ((App)Application.Current).Navigator.ShowMain(user, closing: this);
    }
}
