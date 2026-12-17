using HostelManagement.Core.Data;
using HostelManagement.Core.Domain;
using Microsoft.EntityFrameworkCore;

namespace HostelManagement.Core.Services;

/// <summary>Adds, edits, lists and removes rooms.</summary>
public sealed class RoomService(IDbContextFactory<HostelDbContext> dbFactory)
{
    /// <summary>All rooms, optionally filtered by room number or description.</summary>
    public async Task<IReadOnlyList<RoomSummary>> ListAsync(string? search = null, bool onlyAvailable = false, CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        var query = db.Rooms.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = Search.ContainsPattern(search);
            query = query.Where(r =>
                EF.Functions.Like(r.Number, pattern, Search.EscapeCharacter) ||
                EF.Functions.Like(r.Description, pattern, Search.EscapeCharacter));
        }

        if (onlyAvailable)
        {
            query = query.Where(r => r.Students.Count < r.Capacity);
        }

        var rooms = await query
            .Select(r => new RoomSummary(r.Id, r.Number, r.Type, r.Capacity, r.Students.Count, r.MonthlyRent, r.Description))
            .ToListAsync(ct);

        // Natural order so "2" comes before "10" (the old app sorted room numbers as text).
        return [.. rooms.OrderBy(r => r.Number.Length).ThenBy(r => r.Number, StringComparer.OrdinalIgnoreCase)];
    }

    public async Task<RoomSummary> AddAsync(RoomInput input, CancellationToken ct = default)
    {
        var clean = Validate(input);
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        await EnsureNumberIsFreeAsync(db, clean.Number, exceptId: null, ct);

        var room = new Room
        {
            Number = clean.Number,
            Type = clean.Type,
            Capacity = clean.Capacity,
            MonthlyRent = clean.MonthlyRent,
            Description = clean.Description ?? "",
        };
        db.Rooms.Add(room);
        await db.SaveChangesAsync(ct);

        return new RoomSummary(room.Id, room.Number, room.Type, room.Capacity, 0, room.MonthlyRent, room.Description);
    }

    public async Task UpdateAsync(int roomId, RoomInput input, CancellationToken ct = default)
    {
        var clean = Validate(input);
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        var room = await db.Rooms.Include(r => r.Students).SingleOrDefaultAsync(r => r.Id == roomId, ct)
            ?? throw new HostelRuleException("That room no longer exists.");

        await EnsureNumberIsFreeAsync(db, clean.Number, exceptId: roomId, ct);

        // Fixes a 2018 bug: shrinking a room below its occupants left a negative free-bed count.
        if (clean.Capacity < room.Students.Count)
        {
            throw new HostelRuleException(
                $"Room {room.Number} has {room.Students.Count} students, so it needs at least {room.Students.Count} beds.");
        }

        room.Number = clean.Number;
        room.Type = clean.Type;
        room.Capacity = clean.Capacity;
        room.MonthlyRent = clean.MonthlyRent;
        room.Description = clean.Description ?? "";
        await db.SaveChangesAsync(ct);
    }

    /// <summary>Deletes an empty room. Refuses if students still live in it.</summary>
    public async Task DeleteAsync(int roomId, CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        var room = await db.Rooms.SingleOrDefaultAsync(r => r.Id == roomId, ct);
        if (room is null)
        {
            return; // Already gone; nothing to do.
        }

        // The 2018 schema cascaded this delete to every student in the room.
        var occupants = await db.Students.CountAsync(s => s.RoomId == roomId, ct);
        if (occupants > 0)
        {
            throw new HostelRuleException(
                $"Room {room.Number} still has {occupants} student(s). Move or remove them first.");
        }

        db.Rooms.Remove(room);
        await db.SaveChangesAsync(ct);
    }

    private static RoomInput Validate(RoomInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        if (!Enum.IsDefined(input.Type))
        {
            throw new HostelRuleException("Pick a room type.");
        }

        return input with
        {
            Number = Check.Required(input.Number, "Room number", 20),
            Capacity = Check.AtLeast(input.Capacity, 1, "Number of beds"),
            MonthlyRent = Check.NotNegative(input.MonthlyRent, "Rent"),
            Description = Check.Optional(input.Description, "Description", 200),
        };
    }

    private static async Task EnsureNumberIsFreeAsync(HostelDbContext db, string number, int? exceptId, CancellationToken ct)
    {
        // Number uses a case-insensitive collation, so "b-12" and "B-12" count as the same room.
        if (await db.Rooms.AnyAsync(r => r.Number == number && r.Id != exceptId, ct))
        {
            throw new HostelRuleException($"There is already a room {number}.");
        }
    }
}
