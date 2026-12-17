using HostelManagement.Core.Domain;

namespace HostelManagement.Core.Services;

// Plain records passed between the services and any front end (WPF today, maybe
// a Mac app later). Inputs are what a form collects; summaries are what a list shows.

/// <summary>What the room form collects.</summary>
public sealed record RoomInput(string Number, RoomType Type, int Capacity, decimal MonthlyRent, string? Description);

/// <summary>A room as shown in lists, with its live bed counts.</summary>
public sealed record RoomSummary(
    int Id,
    string Number,
    RoomType Type,
    int Capacity,
    int Occupied,
    decimal MonthlyRent,
    string Description)
{
    public int FreeBeds => Capacity - Occupied;

    public bool IsAvailable => FreeBeds > 0;
}

/// <summary>What the student form collects.</summary>
public sealed record StudentInput(string Name, string Usn, string Phone, string Email, int RoomId, bool TakesMess);

/// <summary>A student as shown in lists, with their room number.</summary>
public sealed record StudentSummary(
    int Id,
    string Name,
    string Usn,
    string Phone,
    string Email,
    bool TakesMess,
    int RoomId,
    string RoomNumber);

/// <summary>What the mess expense form collects.</summary>
public sealed record MessExpenseInput(string ItemName, int Quantity, decimal TotalPrice, int Year, int Month);

/// <summary>A signed-in warden or admin.</summary>
public sealed record SignedInUser(int Id, string Username);

/// <summary>Headline numbers for the dashboard.</summary>
public sealed record DashboardStats(
    int RoomCount,
    int AvailableRooms,
    int TotalBeds,
    int OccupiedBeds,
    int StudentCount,
    int MessStudentCount,
    decimal MessSpendThisMonth)
{
    public int FreeBeds => TotalBeds - OccupiedBeds;

    /// <summary>Share of beds in use, 0 to 1.</summary>
    public double Occupancy => TotalBeds == 0 ? 0 : (double)OccupiedBeds / TotalBeds;
}
