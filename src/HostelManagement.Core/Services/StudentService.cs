using HostelManagement.Core.Data;
using HostelManagement.Core.Domain;
using Microsoft.EntityFrameworkCore;

namespace HostelManagement.Core.Services;

/// <summary>Adds students to rooms, edits them, moves them and checks them out.</summary>
public sealed class StudentService(IDbContextFactory<HostelDbContext> dbFactory)
{
    /// <summary>All students, optionally filtered by name, USN or room number.</summary>
    public async Task<IReadOnlyList<StudentSummary>> ListAsync(string? search = null, bool onlyMess = false, CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        var query = db.Students.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = Search.ContainsPattern(search);
            query = query.Where(s =>
                EF.Functions.Like(s.Name, pattern, Search.EscapeCharacter) ||
                EF.Functions.Like(s.Usn, pattern, Search.EscapeCharacter) ||
                EF.Functions.Like(s.Room!.Number, pattern, Search.EscapeCharacter));
        }

        if (onlyMess)
        {
            query = query.Where(s => s.TakesMess);
        }

        // A proper join on RoomId. The old student search joined students and rooms
        // with no condition, listing every student once per room.
        return await query
            .OrderBy(s => s.Name)
            .Select(s => new StudentSummary(s.Id, s.Name, s.Usn, s.Phone, s.Email, s.TakesMess, s.RoomId, s.Room!.Number))
            .ToListAsync(ct);
    }

    /// <summary>Adds a student to a room that has a free bed.</summary>
    public async Task<int> AddAsync(StudentInput input, CancellationToken ct = default)
    {
        var clean = Validate(input);
        await using var db = await dbFactory.CreateDbContextAsync(ct);

        // One transaction for "is there a bed?" and "take it", so two quick
        // clicks can't both get the last bed.
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        await EnsureUsnIsFreeAsync(db, clean.Usn, exceptId: null, ct);
        await EnsureRoomHasFreeBedAsync(db, clean.RoomId, ct);

        var student = new Student
        {
            Name = clean.Name,
            Usn = clean.Usn,
            Phone = clean.Phone,
            Email = clean.Email,
            RoomId = clean.RoomId,
            TakesMess = clean.TakesMess,
        };
        db.Students.Add(student);
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return student.Id;
    }

    /// <summary>Updates a student's details, including moving them to another room.</summary>
    public async Task UpdateAsync(int studentId, StudentInput input, CancellationToken ct = default)
    {
        var clean = Validate(input);
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        await using var transaction = await db.Database.BeginTransactionAsync(ct);

        var student = await db.Students.SingleOrDefaultAsync(s => s.Id == studentId, ct)
            ?? throw new HostelRuleException("That student no longer exists.");

        await EnsureUsnIsFreeAsync(db, clean.Usn, exceptId: studentId, ct);
        if (student.RoomId != clean.RoomId)
        {
            // The 2018 app couldn't move a student at all; its update ignored the room.
            await EnsureRoomHasFreeBedAsync(db, clean.RoomId, ct);
        }

        student.Name = clean.Name;
        student.Usn = clean.Usn;
        student.Phone = clean.Phone;
        student.Email = clean.Email;
        student.RoomId = clean.RoomId;
        student.TakesMess = clean.TakesMess;
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
    }

    /// <summary>Removes a student, which frees their bed.</summary>
    public async Task DeleteAsync(int studentId, CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        await db.Students.Where(s => s.Id == studentId).ExecuteDeleteAsync(ct);
    }

    private static StudentInput Validate(StudentInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        if (input.RoomId <= 0)
        {
            throw new HostelRuleException("Pick a room for the student.");
        }

        return input with
        {
            Name = Check.Required(input.Name, "Name", 100),
            Usn = Check.Required(input.Usn, "USN", 20).ToUpperInvariant(),
            Phone = Check.Phone(input.Phone),
            Email = Check.Email(input.Email),
        };
    }

    private static async Task EnsureUsnIsFreeAsync(HostelDbContext db, string usn, int? exceptId, CancellationToken ct)
    {
        if (await db.Students.AnyAsync(s => s.Usn == usn && s.Id != exceptId, ct))
        {
            throw new HostelRuleException($"A student with USN {usn} already has a room.");
        }
    }

    private static async Task EnsureRoomHasFreeBedAsync(HostelDbContext db, int roomId, CancellationToken ct)
    {
        var room = await db.Rooms
            .Where(r => r.Id == roomId)
            .Select(r => new { r.Number, r.Capacity, Occupied = r.Students.Count })
            .SingleOrDefaultAsync(ct)
            ?? throw new HostelRuleException("That room no longer exists.");

        if (room.Occupied >= room.Capacity)
        {
            throw new HostelRuleException($"Room {room.Number} is full ({room.Capacity} of {room.Capacity} beds taken).");
        }
    }
}
