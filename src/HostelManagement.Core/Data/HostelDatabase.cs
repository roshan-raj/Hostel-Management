using Microsoft.EntityFrameworkCore;

namespace HostelManagement.Core.Data;

/// <summary>Where the database lives and how it is brought up to date.</summary>
public static class HostelDatabase
{
    /// <summary>
    /// Default database file in the user's local app-data folder:
    /// <c>%LOCALAPPDATA%\HostelManagement\hostel.db</c> on Windows and
    /// <c>~/Library/Application Support/HostelManagement/hostel.db</c> on macOS.
    /// </summary>
    public static string DefaultPath =>
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "HostelManagement",
            "hostel.db");

    /// <summary>Creates the database if needed and applies any pending migrations.</summary>
    public static async Task MigrateAsync(HostelDbContextFactory factory, CancellationToken cancellationToken = default)
    {
        await using var db = factory.CreateDbContext();
        await db.Database.MigrateAsync(cancellationToken);
    }
}
