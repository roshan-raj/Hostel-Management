using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using HostelManagement.Core.Data;
using HostelManagement.Core.Services;
using HostelManagement.Wpf.ViewModels;
using HostelManagement.Wpf.Views;
using Microsoft.Extensions.DependencyInjection;

namespace HostelManagement.Wpf.Services;

/// <summary>
/// Renders each screen of the demo data to a PNG and exits. Used by CI to produce the
/// README screenshots (<c>HostelManagement.exe --snapshots folder</c>).
/// </summary>
internal sealed class SnapshotRunner(IServiceProvider services)
{
    /// <summary>
    /// Runs <see cref="RunAsync"/> and returns the process exit code. A WPF app has no
    /// console, so a failure is written to <c>error.txt</c> in the folder for CI to show.
    /// </summary>
    public async Task<int> TryRunAsync(string folder)
    {
        try
        {
            await RunAsync(folder);
            return 0;
        }
#pragma warning disable CA1031 // Any failure should end the run with a readable message.
        catch (Exception ex)
#pragma warning restore CA1031
        {
            Directory.CreateDirectory(folder);
            await File.WriteAllTextAsync(Path.Combine(folder, "error.txt"), ex.ToString());
            return 1;
        }
    }

    public async Task RunAsync(string folder)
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
        // A borderless window isn't shrunk to fit the screen, so the whole
        // 1280 x 800 layout gets drawn even on a small CI display.
        var window = new MainWindow
        {
            DataContext = main,
            WindowStyle = WindowStyle.None,
            ResizeMode = ResizeMode.NoResize,
            WindowStartupLocation = WindowStartupLocation.Manual,
            Left = 0,
            Top = 0,
            Width = 1280,
            Height = 800,
            ShowInTaskbar = false,
        };
        window.Show();
        FixSize(window, 1280, 800);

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
        await Task.Delay(400);
        await Dispatcher.CurrentDispatcher.InvokeAsync(() => { }, DispatcherPriority.ApplicationIdle);
    }

    private static void Save(Window window, string path)
    {
        var content = (FrameworkElement)window.Content;
        var width = (int)Math.Ceiling(content.ActualWidth);
        var height = (int)Math.Ceiling(content.ActualHeight);

        // Always 96 DPI so the PNGs are the same size on every machine.
        var bitmap = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);

        // Paint the window background first so the PNG isn't transparent,
        // then the content itself on top.
        var background = new DrawingVisual();
        using (var context = background.RenderOpen())
        {
            context.DrawRectangle(window.Background ?? Brushes.White, null, new Rect(0, 0, width, height));
        }

        bitmap.Render(background);
        bitmap.Render(content);

        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using var file = File.Create(path);
        encoder.Save(file);
    }

    /// <summary>
    /// Lays the window's content out at a fixed size. CI runners have small screens,
    /// and Windows shrinks windows to fit them, which would crop the screenshots.
    /// </summary>
    private static void FixSize(Window window, double width, double height)
    {
        var content = (FrameworkElement)window.Content;
        content.Width = width;
        content.Height = height;
        content.HorizontalAlignment = HorizontalAlignment.Left;
        content.VerticalAlignment = VerticalAlignment.Top;
    }
}
