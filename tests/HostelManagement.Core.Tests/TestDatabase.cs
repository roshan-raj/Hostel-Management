using HostelManagement.Core.Data;
using HostelManagement.Core.Security;
using HostelManagement.Core.Services;
using Microsoft.Data.Sqlite;

namespace HostelManagement.Core.Tests;

/// <summary>
/// A fresh in-memory SQLite database per test, with the real migrations applied,
/// so tests exercise the same schema and constraints as the app.
/// </summary>
public sealed class TestDatabase : IAsyncDisposable
{
    private readonly SqliteConnection _connection;

    private TestDatabase(SqliteConnection connection)
    {
        _connection = connection;
        Factory = HostelDbContextFactory.ForConnection(connection);
        // A low iteration count keeps tests fast; the format is the same.
        Auth = new AuthService(Factory, new PasswordHasher(iterations: 1_000));
        Rooms = new RoomService(Factory);
        Students = new StudentService(Factory);
        Mess = new MessService(Factory);
    }

    public HostelDbContextFactory Factory { get; }
    public AuthService Auth { get; }
    public RoomService Rooms { get; }
    public StudentService Students { get; }
    public MessService Mess { get; }

    public static async Task<TestDatabase> CreateAsync()
    {
        var connection = new SqliteConnection("Data Source=:memory:;Foreign Keys=True");
        await connection.OpenAsync();
        var database = new TestDatabase(connection);
        await HostelDatabase.MigrateAsync(database.Factory);
        return database;
    }

    public ValueTask DisposeAsync() => _connection.DisposeAsync();

    public static StudentInput Student(int roomId, string usn = "4SF22CS001", string name = "Test Student") =>
        new(name, usn, "+91 98450 12345", "student@example.edu", roomId, TakesMess: true);
}
