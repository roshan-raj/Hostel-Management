using System.Globalization;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Threading;
using HostelManagement.Presentation.Services;
using HostelManagement.Wpf.Services;
using Microsoft.Extensions.DependencyInjection;

namespace HostelManagement.Wpf;

/// <summary>
/// Start-up: reads the command line, opens (or creates) the database, wires up the
/// services and shows the sign-in window.
/// </summary>
public partial class App : Application
{
    private ServiceProvider? _services;

    /// <summary>Opens the sign-in or main window (used by window code-behind).</summary>
    public WindowNavigator Navigator =>
        _services?.GetRequiredService<WindowNavigator>() ?? throw new InvalidOperationException("The app hasn't started yet.");

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        DispatcherUnhandledException += OnUnhandledException;

        // Format numbers and dates the way this PC is set up (e.g. ₹1,00,000 on en-IN).
        // WPF bindings default to en-US otherwise.
        FrameworkElement.LanguageProperty.OverrideMetadata(
            typeof(FrameworkElement),
            new FrameworkPropertyMetadata(XmlLanguage.GetLanguage(CultureInfo.CurrentCulture.IetfLanguageTag)));

        var options = AppOptions.Parse(e.Args);
        try
        {
            _services = await BuildServicesAsync(options);
        }
#pragma warning disable CA1031 // Show any start-up failure instead of closing silently.
        catch (Exception ex)
#pragma warning restore CA1031
        {
            MessageBox.Show(
                $"The database at\n{options.DatabasePath}\ncouldn't be opened.\n\n{ex.Message}",
                "Hostel Management",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            Shutdown(1);
            return;
        }

        if (options.SnapshotFolder is not null)
        {
            // Windows open and close one after another here, so don't let closing
            // the sign-in window end the app before the other screens are rendered.
            ShutdownMode = ShutdownMode.OnExplicitShutdown;
            Shutdown(await new SnapshotRunner(_services).TryRunAsync(options.SnapshotFolder));
            return;
        }

        _services.GetRequiredService<WindowNavigator>().ShowSignIn();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _services?.Dispose();
        base.OnExit(e);
    }

    private static Task<ServiceProvider> BuildServicesAsync(AppOptions options) =>
        AppServices.BuildAsync(options, services => services
            .AddSingleton<IDialogService, DialogService>()
            .AddSingleton<WindowNavigator>());

    private void OnUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        System.Diagnostics.Trace.TraceError(e.Exception.ToString());
        MessageBox.Show(
            "Something unexpected went wrong. Your saved data is safe; the last action may not have finished.",
            "Hostel Management",
            MessageBoxButton.OK,
            MessageBoxImage.Error);
        e.Handled = true;
    }
}
