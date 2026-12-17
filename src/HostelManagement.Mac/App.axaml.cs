using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using HostelManagement.Mac.Services;
using HostelManagement.Mac.Views;
using HostelManagement.Presentation.Services;
using Microsoft.Extensions.DependencyInjection;

namespace HostelManagement.Mac;

/// <summary>
/// Start-up: opens (or creates) the database, wires up the services and shows the
/// sign-in window. The snapshot mode builds its own services instead.
/// </summary>
public partial class App : Application
{
    private ServiceProvider? _services;

    /// <summary>Command line for a normal run, set by <see cref="Program"/>.</summary>
    internal static AppOptions? Options { get; set; }

    /// <summary>Opens the sign-in or main window (used by window code-behind).</summary>
    internal WindowNavigator Navigator =>
        _services?.GetRequiredService<WindowNavigator>() ?? throw new InvalidOperationException("The app hasn't started yet.");

    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override async void OnFrameworkInitializationCompleted()
    {
        base.OnFrameworkInitializationCompleted();

        // Snapshot mode has no lifetime; it drives the windows itself.
        if (ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime desktop || Options is null)
        {
            return;
        }

        // Closing the last window quits, like the Windows app. Signing in or out
        // opens the next window before closing the old one, so that never counts.
        desktop.ShutdownMode = ShutdownMode.OnLastWindowClose;
        desktop.Exit += (_, _) => _services?.Dispose();

        try
        {
            _services = await BuildServicesAsync(Options);
        }
#pragma warning disable CA1031 // Show any start-up failure instead of closing silently.
        catch (Exception ex)
#pragma warning restore CA1031
        {
            var error = new MessageWindow(
                "Hostel Management",
                $"The database at\n{Options.DatabasePath}\ncouldn't be opened.\n\n{ex.Message}");
            error.Show();
            return;
        }

        _services.GetRequiredService<WindowNavigator>().ShowSignIn();
    }

    /// <summary>Builds the shared services plus this app's dialog and window helpers.</summary>
    internal static Task<ServiceProvider> BuildServicesAsync(AppOptions options) =>
        AppServices.BuildAsync(options, services => services
            .AddSingleton<IDialogService, DialogService>()
            .AddSingleton<WindowNavigator>());
}
