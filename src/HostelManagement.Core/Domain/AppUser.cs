namespace HostelManagement.Core.Domain;

/// <summary>A warden or admin who can sign in to the app.</summary>
public class AppUser
{
    public int Id { get; set; }

    public string Username { get; set; } = "";

    /// <summary>
    /// Salted PBKDF2 hash produced by <see cref="Security.PasswordHasher"/>.
    /// The plain-text password is never stored (the 2018 version stored it as-is).
    /// </summary>
    public string PasswordHash { get; set; } = "";
}
