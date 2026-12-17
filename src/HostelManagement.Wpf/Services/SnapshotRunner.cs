using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using HostelManagement.Core.Data;
using HostelManagement.Core.Services;
using HostelManagement.Presentation.ViewModels;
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
        // Borderless so the window's frame doesn't eat into the screenshot area.
        var window = new MainWindow
        {
            DataContext = main,
            WindowStyle = WindowStyle.None,
            ResizeMode = ResizeMode.NoResize,
            WindowStartupLocation = WindowStartupLocation.Manual,
            Left = 0,
            Top = 0,
            MinWidth = 0,
            MinHeight = 0,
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

        // ActualWidth/Height are before any LayoutTransform, i.e. the full design size.
        var width = (int)Math.Ceiling(content.ActualWidth);
        var height = (int)Math.Ceiling(content.ActualHeight);
        var area = new Rect(0, 0, width, height);
        var scale = content.LayoutTransform.Value.M11;

        // Paint the window background first so the PNG isn't transparent, then the
        // content through a brush pinned to exactly the content's own area. Always
        // 96 DPI so the PNGs are the same size on every machine.
        var visual = new DrawingVisual();
        using (var context = visual.RenderOpen())
        {
            context.DrawRectangle(window.Background ?? Brushes.White, null, area);
            var brush = new VisualBrush(content)
            {
                Stretch = Stretch.Fill,
                ViewboxUnits = BrushMappingMode.Absolute,
                // The brush sees the content as drawn on screen, after the
                // LayoutTransform, so map that smaller area back to full size.
                Viewbox = new Rect(0, 0, width * scale, height * scale),
            };
            context.DrawRectangle(brush, null, area);
        }

        var bitmap = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(visual);

        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using var file = File.Create(path);
        encoder.Save(file);
    }

    /// <summary>
    /// Lays the window's content out at a fixed design size, shown at 75% so the window
    /// fits on the small screens of CI runners. Windows shrinks a window that is larger
    /// than the screen, and WPF would then clip the content.
    /// </summary>
    private static void FixSize(Window window, double width, double height)
    {
        const double scale = 0.75;
        var content = (FrameworkElement)window.Content;
        content.Width = width;
        content.Height = height;
        content.LayoutTransform = new ScaleTransform(scale, scale);
        window.Width = width * scale;
        window.Height = height * scale;
    }
}
