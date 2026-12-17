using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using HostelManagement.Core.Services;
using HostelManagement.Mac.Views;
using HostelManagement.Presentation.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace HostelManagement.Mac.Services;

/// <summary>Switches between the sign-in window and the main window.</summary>
/// <remarks>
/// The next window is always shown before the current one closes, so the app never
/// has zero windows open (which would quit it) during a sign-in or sign-out.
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
        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = next;
        }

        next.Show();
        closing?.Close();
    }
}
