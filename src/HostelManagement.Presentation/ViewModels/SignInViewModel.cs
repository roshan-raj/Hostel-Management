using CommunityToolkit.Mvvm.ComponentModel;
using HostelManagement.Core.Services;

namespace HostelManagement.Presentation.ViewModels;

/// <summary>
/// The first window. On a brand-new database it creates the first warden account;
/// after that it signs in.
/// </summary>
public sealed partial class SignInViewModel(AuthService auth) : ObservableObject
{
    /// <summary>Raised after a successful sign-in or account setup.</summary>
    public event EventHandler<SignedInUser>? SignedIn;

    /// <summary>True when no account exists yet, so the window shows the setup form.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Heading), nameof(Subheading), nameof(ActionLabel))]
    public partial bool IsFirstRun { get; set; }

    [ObservableProperty]
    public partial string Username { get; set; } = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    public partial string ErrorMessage { get; set; } = "";

    [ObservableProperty]
    public partial bool IsBusy { get; set; }

    public bool HasError => ErrorMessage.Length > 0;

    public string Heading => IsFirstRun ? "Set up your hostel" : "Welcome back";

    public string Subheading => IsFirstRun
        ? $"Create the warden account you'll sign in with. Use a password of at least {AuthService.MinimumPasswordLength} characters."
        : "Sign in to manage rooms, students and the mess.";

    public string ActionLabel => IsFirstRun ? "Create account" : "Sign in";

    public async Task InitializeAsync() => IsFirstRun = !await auth.HasAnyUserAsync();

    /// <summary>
    /// Called by the window with the password box contents. Passwords aren't bound
    /// to properties so they don't sit in memory as plain strings longer than needed.
    /// </summary>
    public async Task SubmitAsync(string password, string confirmPassword)
    {
        if (IsBusy)
        {
            return;
        }

        ErrorMessage = "";
        IsBusy = true;
        try
        {
            SignedInUser? user;
            if (IsFirstRun)
            {
                if (password != confirmPassword)
                {
                    ErrorMessage = "The two passwords don't match.";
                    return;
                }

                user = await auth.CreateUserAsync(Username, password);
            }
            else
            {
                user = await auth.SignInAsync(Username, password);
                if (user is null)
                {
                    ErrorMessage = "That username and password don't match.";
                    return;
                }
            }

            SignedIn?.Invoke(this, user);
        }
        catch (HostelRuleException rule)
        {
            ErrorMessage = rule.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }
}
