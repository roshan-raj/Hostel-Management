namespace HostelManagement.Core.Domain;

/// <summary>A student who lives in the hostel.</summary>
public class Student
{
    public int Id { get; set; }

    public string Name { get; set; } = "";

    /// <summary>University seat number (USN). Unique per student.</summary>
    public string Usn { get; set; } = "";

    public string Phone { get; set; } = "";

    public string Email { get; set; } = "";

    /// <summary>Whether the student has signed up for the hostel mess.</summary>
    public bool TakesMess { get; set; }

    public int RoomId { get; set; }

    public Room? Room { get; set; }
}
