using HostelManagement.Core.Data;
using HostelManagement.Core.Domain;
using HostelManagement.Core.Security;
using Microsoft.EntityFrameworkCore;

namespace HostelManagement.Core.Services;

/// <summary>Warden accounts: first-run setup, sign-in and password changes.</summary>
/// <remarks>
/// There is no built-in default account. On first run the app asks for a username
/// and password and creates the first account (the 2018 version needed someone to
/// type a row straight into the SQL table, with the password in plain text).
/// </remarks>
public sealed class AuthService(IDbContextFactory<HostelDbContext> dbFactory, PasswordHasher hasher)
{
    public const int MinimumPasswordLength = 8;

    // Checked when the username doesn't exist, so a wrong username takes as long as
    // a wrong password and the timing doesn't reveal which usernames are real.
    private readonly Lazy<string> _decoyHash = new(() => hasher.Hash(Guid.NewGuid().ToString()));

    /// <summary>True once at least one account exists (false means show first-run setup).</summary>
    public async Task<bool> HasAnyUserAsync(CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        return await db.Users.AnyAsync(ct);
    }

    public async Task<SignedInUser> CreateUserAsync(string username, string password, CancellationToken ct = default)
    {
        var name = Check.Required(username, "Username", 50);
        CheckPasswordStrength(password);

        await using var db = await dbFactory.CreateDbContextAsync(ct);
        if (await db.Users.AnyAsync(u => u.Username == name, ct))
        {
            throw new HostelRuleException($"The username {name} is already taken.");
        }

        var user = new AppUser { Username = name, PasswordHash = hasher.Hash(password) };
        db.Users.Add(user);
        await db.SaveChangesAsync(ct);
        return new SignedInUser(user.Id, user.Username);
    }

    /// <summary>Returns the user if the username and password match, otherwise null.</summary>
    public async Task<SignedInUser?> SignInAsync(string username, string password, CancellationToken ct = default)
    {
        var name = username?.Trim() ?? "";
        password ??= "";

        await using var db = await dbFactory.CreateDbContextAsync(ct);
        var user = await db.Users.AsNoTracking().SingleOrDefaultAsync(u => u.Username == name, ct);

        // PBKDF2 is deliberately slow, so run it off the UI thread.
        var matches = await Task.Run(() => PasswordHasher.Verify(password, user?.PasswordHash ?? _decoyHash.Value), ct);
        return user is not null && matches ? new SignedInUser(user.Id, user.Username) : null;
    }

    public async Task ChangePasswordAsync(int userId, string currentPassword, string newPassword, CancellationToken ct = default)
    {
        CheckPasswordStrength(newPassword);
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        var user = await db.Users.SingleOrDefaultAsync(u => u.Id == userId, ct)
            ?? throw new HostelRuleException("That account no longer exists.");

        if (!PasswordHasher.Verify(currentPassword ?? "", user.PasswordHash))
        {
            throw new HostelRuleException("The current password is wrong.");
        }

        user.PasswordHash = hasher.Hash(newPassword);
        await db.SaveChangesAsync(ct);
    }

    private static void CheckPasswordStrength(string? password)
    {
        if (password is null || password.Length < MinimumPasswordLength)
        {
            throw new HostelRuleException($"Use a password of at least {MinimumPasswordLength} characters.");
        }
    }
}
