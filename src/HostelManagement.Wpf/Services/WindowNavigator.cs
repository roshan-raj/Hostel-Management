using System.Windows;
using HostelManagement.Core.Services;
using HostelManagement.Presentation.ViewModels;
using HostelManagement.Wpf.Views;
using Microsoft.Extensions.DependencyInjection;

namespace HostelManagement.Wpf.Services;

/// <summary>
/// Switches between the sign-in window and the main window.
/// </summary>
/// <remarks>
/// The next window is always shown before the current one closes, and windows are
/// closed rather than hidden. The 2018 app hid its login form and opened a new one on
/// every sign-out, so closing the last visible window left the program running
/// in the background.
/// </remarks>
public sealed class WindowNavigator(IServiceProvider services)
{
    public SignInWindow ShowSignIn(Window? closing = null)
    {
        var window = new SignInWindow { DataContext = services.GetRequiredService<SignInViewModel>() };
        Swap(window, closing);
        return window;
    }

    public MainWindow ShowMain(SignedInUser user, Window? closing = null)
    {
        var viewModel = services.GetRequiredService<MainViewModel>();
        viewModel.SignedIn(user);
        var window = new MainWindow { DataContext = viewModel };
        Swap(window, closing);
        return window;
    }

    private static void Swap(Window next, Window? closing)
    {
        Application.Current.MainWindow = next;
        next.Show();
        closing?.Close();
    }
}
