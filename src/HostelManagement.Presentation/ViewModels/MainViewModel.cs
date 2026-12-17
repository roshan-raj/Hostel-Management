using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HostelManagement.Core.Services;

namespace HostelManagement.Presentation.ViewModels;

/// <summary>The main window: left-hand menu, the open page, and the signed-in user.</summary>
public sealed partial class MainViewModel : ObservableObject
{
    public MainViewModel(DashboardViewModel dashboard, RoomsViewModel rooms, StudentsViewModel students, MessViewModel mess)
    {
        Pages = [dashboard, rooms, students, mess];
        SelectedPage = dashboard;
    }

    /// <summary>Raised when the user chooses Sign out.</summary>
    public event EventHandler? SignedOut;

    public IReadOnlyList<PageViewModel> Pages { get; }

    [ObservableProperty]
    public partial PageViewModel SelectedPage { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Initials))]
    public partial string Username { get; set; } = "";

    /// <summary>First letter of the username, for the round avatar.</summary>
    public string Initials => Username.Length > 0 ? Username[..1].ToUpperInvariant() : "?";

    public void SignedIn(SignedInUser user) => Username = user.Username;

    /// <summary>Refreshes a page every time it's opened, so numbers are never stale.</summary>
    partial void OnSelectedPageChanged(PageViewModel value) => _ = value.LoadAsync();

    [RelayCommand]
    private void SignOut() => SignedOut?.Invoke(this, EventArgs.Empty);
}
