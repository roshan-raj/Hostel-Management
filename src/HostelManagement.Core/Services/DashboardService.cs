using HostelManagement.Core.Data;
using Microsoft.EntityFrameworkCore;

namespace HostelManagement.Core.Services;

/// <summary>Headline numbers for the home screen.</summary>
public sealed class DashboardService(IDbContextFactory<HostelDbContext> dbFactory, MessService mess, TimeProvider clock)
{
    public async Task<DashboardStats> GetAsync(CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        var rooms = await db.Rooms
            .Select(r => new { r.Capacity, Occupied = r.Students.Count })
            .ToListAsync(ct);
        var students = await db.Students.CountAsync(ct);
        var messStudents = await db.Students.CountAsync(s => s.TakesMess, ct);

        var today = clock.GetLocalNow();
        var spend = await mess.MonthTotalAsync(today.Year, today.Month, ct);

        return new DashboardStats(
            RoomCount: rooms.Count,
            AvailableRooms: rooms.Count(r => r.Occupied < r.Capacity),
            TotalBeds: rooms.Sum(r => r.Capacity),
            OccupiedBeds: rooms.Sum(r => r.Occupied),
            StudentCount: students,
            MessStudentCount: messStudents,
            MessSpendThisMonth: spend);
    }
}
