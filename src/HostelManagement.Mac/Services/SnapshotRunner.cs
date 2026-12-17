using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using HostelManagement.Core.Data;
using HostelManagement.Core.Services;
using HostelManagement.Mac.Views;
using HostelManagement.Presentation.Services;
using HostelManagement.Presentation.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace HostelManagement.Mac.Services;

/// <summary>
/// Renders each screen of the demo data to a PNG and exits. Used by CI to produce the
/// README screenshots (<c>HostelManagement --snapshots folder</c>).
/// </summary>
/// <remarks>
/// It runs Avalonia's headless platform with real Skia drawing, so no windows open and
/// no screen is needed. That means it also works on Linux, which is handy for checking
/// the Mac screens without a Mac.
/// </remarks>
internal static class SnapshotRunner
{
    private const int Width = 1280;
    private const int Height = 800;

    /// <summary>Starts the headless app, takes the screenshots and returns the exit code.</summary>
    public static int Run(AppOptions options)
    {
        var folder = options.SnapshotFolder ?? throw new ArgumentException("No snapshot folder.", nameof(options));
        Program.BuildHeadlessApp().SetupWithoutStarting();

        var exitCode = 1;
        using var done = new CancellationTokenSource();
        Dispatcher.UIThread.Post(async () =>
        {
            try
            {
                await using var services = await App.BuildServicesAsync(options);
                await RunAsync(services, folder);
                exitCode = 0;
            }
#pragma warning disable CA1031 // Any failure should end the run with a readable message.
            catch (Exception ex)
#pragma warning restore CA1031
            {
                await Console.Error.WriteLineAsync(ex.ToString());
            }
            finally
            {
                await done.CancelAsync();
            }
        });
        Dispatcher.UIThread.MainLoop(done.Token);
        return exitCode;
    }

    private static async Task RunAsync(IServiceProvider services, string folder)
    {
        Directory.CreateDirectory(folder);

        // Sign-in screen
        var signIn = new SignInWindow { DataContext = services.GetRequiredService<SignInViewModel>() };
        signIn.Show();
        await SettleAsync();
        Save(signIn, Path.Combine(folder, "sign-in.png"));
        signIn.Close();

        // Main window, one shot per page
        var user = await services.GetRequiredService<AuthService>().SignInAsync(DemoData.Username, DemoData.Password)
            ?? throw new InvalidOperationException("Demo account missing.");
        var main = services.GetRequiredService<MainViewModel>();
        main.SignedIn(user);
        var window = new MainWindow { DataContext = main, Width = Width, Height = Height };
        window.Show();

        foreach (var page in main.Pages)
        {
            main.SelectedPage = page;
            await page.LoadAsync();
            await SettleAsync();
            Save(window, Path.Combine(folder, $"{page.Title.ToLowerInvariant()}.png"));
        }

        // Rooms and students again with the edit panel open
        var rooms = main.Pages.OfType<RoomsViewModel>().Single();
        main.SelectedPage = rooms;
        await rooms.LoadAsync();
        rooms.SelectedRoom = rooms.Rooms.FirstOrDefault(r => r.Occupied > 0);
        await SettleAsync();
        Save(window, Path.Combine(folder, "rooms-edit.png"));

        var students = main.Pages.OfType<StudentsViewModel>().Single();
        main.SelectedPage = students;
        await students.LoadAsync();
        await students.NewStudentCommand.ExecuteAsync(null);
        await SettleAsync();
        Save(window, Path.Combine(folder, "students-add.png"));

        window.Close();
    }

    /// <summary>Lets bindings, layout and rendering catch up before a screenshot.</summary>
    private static async Task SettleAsync()
    {
        await Task.Delay(300);
        Dispatcher.UIThread.RunJobs();
    }

    private static void Save(Window window, string path)
    {
        // Ticks the render timer, then hands back the frame Skia just drew.
        using var frame = window.CaptureRenderedFrame()
            ?? throw new InvalidOperationException($"Nothing was drawn for {Path.GetFileName(path)}.");
        frame.Save(path, PngBitmapEncoderOptions.Default);
    }
}
