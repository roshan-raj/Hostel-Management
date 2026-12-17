using CommunityToolkit.Mvvm.ComponentModel;
using HostelManagement.Core.Services;

namespace HostelManagement.Presentation.ViewModels;

/// <summary>
/// Base for the pages in the left-hand menu: a title and icon, a busy flag, and
/// one place that turns errors into a friendly banner.
/// </summary>
public abstract partial class PageViewModel : ObservableObject
{
    private int _reloadVersion;

    public abstract string Title { get; }

    /// <summary>Which icon the menu shows. Each app draws it in its own way (a Segoe
    /// font glyph on Windows, a vector path on the Mac).</summary>
    public abstract PageIcon Icon { get; }

    [ObservableProperty]
    public partial bool IsBusy { get; set; }

    /// <summary>Red banner text, e.g. "Room 101 is full". Empty hides the banner.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    public partial string ErrorMessage { get; set; } = "";

    /// <summary>Green banner text after a successful save. Empty hides the banner.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasStatus))]
    public partial string StatusMessage { get; set; } = "";

    public bool HasError => ErrorMessage.Length > 0;

    public bool HasStatus => StatusMessage.Length > 0;

    /// <summary>Reloads the page's data. Called each time the page is opened.</summary>
    public abstract Task LoadAsync();

    /// <summary>
    /// Runs an action, shows <paramref name="success"/> when it works, and shows the
    /// rule message when it breaks a rule. Unexpected errors get a generic message
    /// instead of the raw exception text the 2018 app showed.
    /// </summary>
    protected async Task<bool> RunAsync(Func<Task> action, string? success = null)
    {
        ErrorMessage = "";
        StatusMessage = "";
        IsBusy = true;
        try
        {
            await action();
            StatusMessage = success ?? "";
            return true;
        }
        catch (HostelRuleException rule)
        {
            ErrorMessage = rule.Message;
        }
#pragma warning disable CA1031 // Any other failure is shown as a banner rather than crashing the app.
        catch (Exception ex)
#pragma warning restore CA1031
        {
            System.Diagnostics.Trace.TraceError(ex.ToString());
            ErrorMessage = "Something went wrong while talking to the database. Please try again.";
        }
        finally
        {
            IsBusy = false;
        }

        return false;
    }

    /// <summary>Reloads shortly after the user stops typing in a search box.</summary>
    protected async void ReloadSoon()
    {
        // Each keystroke bumps the version; only the last one, 250 ms later, reloads.
        var version = ++_reloadVersion;
        await Task.Delay(250);
        if (version == _reloadVersion)
        {
            await LoadAsync();
        }
    }
}
