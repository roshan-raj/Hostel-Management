using Avalonia;
using Avalonia.Headless;
using Avalonia.Media;
using HostelManagement.Mac.Services;
using HostelManagement.Presentation.Services;

namespace HostelManagement.Mac;

/// <summary>Entry point. See "Running" in the README for the command-line switches.</summary>
internal static class Program
{
    [STAThread]
    public static int Main(string[] args)
    {
        var options = AppOptions.Parse(args);

        // --snapshots renders each screen to a PNG without opening real windows, then exits.
        if (options.SnapshotFolder is not null)
        {
            return SnapshotRunner.Run(options);
        }

        App.Options = options;
        return BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    /// <summary>Normal start-up. Also used by the Avalonia previewer in IDEs.</summary>
    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();

    /// <summary>Off-screen start-up for snapshots: Skia drawing, no windowing system.</summary>
    public static AppBuilder BuildHeadlessApp() =>
        AppBuilder.Configure<App>()
            .UseSkia()
            .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
            .WithInterFont()
            .With(new FontManagerOptions { DefaultFamilyName = "fonts:Inter#Inter" });
}
