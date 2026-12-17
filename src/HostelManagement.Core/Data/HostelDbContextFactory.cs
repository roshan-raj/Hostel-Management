using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace HostelManagement.Core.Data;

/// <summary>
/// Creates a short-lived <see cref="HostelDbContext"/> for each operation.
/// </summary>
/// <remarks>
/// Desktop apps keep running for hours, so a single long-lived context would
/// cache stale data. The services ask this factory for a fresh context per call
/// and dispose it straight away, which also closes the connection (several
/// 2018 methods forgot to close theirs).
/// </remarks>
public sealed class HostelDbContextFactory(DbContextOptions<HostelDbContext> options)
    : IDbContextFactory<HostelDbContext>
{
    public HostelDbContext CreateDbContext() => new(options);

    /// <summary>Factory for a SQLite database file, created on first use.</summary>
    public static HostelDbContextFactory ForFile(string databasePath)
    {
        var directory = Path.GetDirectoryName(Path.GetFullPath(databasePath));
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = databasePath,
            ForeignKeys = true,
        }.ToString();

        return new HostelDbContextFactory(
            new DbContextOptionsBuilder<HostelDbContext>().UseSqlite(connectionString).Options);
    }

    /// <summary>
    /// Factory over an already-open connection. Used by tests with an in-memory
    /// database, which only lives as long as its connection stays open.
    /// </summary>
    public static HostelDbContextFactory ForConnection(SqliteConnection connection) =>
        new(new DbContextOptionsBuilder<HostelDbContext>().UseSqlite(connection).Options);
}
