namespace HostelManagement.Core.Domain;

/// <summary>Whether a room has air conditioning. Replaces the free-text "AC"/"Non - AC" column.</summary>
public enum RoomType
{
    NonAc = 0,
    Ac = 1,
}

/// <summary>A hostel room that holds up to <see cref="Capacity"/> students.</summary>
/// <remarks>
/// The 2018 version stored the free-bed count and a YES/NO "availability" flag in
/// separate columns and kept them in sync with several UPDATE statements, which
/// drifted (negative beds, full rooms shown as free). Here both values are
/// derived from the students actually assigned, so they can't go out of sync.
/// </remarks>
public class Room
{
    public int Id { get; set; }

    /// <summary>The number painted on the door, e.g. "101" or "B-12". Unique.</summary>
    public string Number { get; set; } = "";

    public RoomType Type { get; set; }

    /// <summary>Total number of beds in the room (at least 1).</summary>
    public int Capacity { get; set; }

    /// <summary>Rent per bed per month, in rupees.</summary>
    public decimal MonthlyRent { get; set; }

    public string Description { get; set; } = "";

    /// <summary>Students currently living in this room.</summary>
    public List<Student> Students { get; set; } = [];
}
