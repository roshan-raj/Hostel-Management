using HostelManagement.Core.Domain;
using HostelManagement.Core.Services;

namespace HostelManagement.Core.Tests;

public class StudentServiceTests
{
    private static async Task<RoomSummary> AddRoomAsync(TestDatabase db, string number = "101", int capacity = 1) =>
        await db.Rooms.AddAsync(new RoomInput(number, RoomType.NonAc, capacity, 4000, null));

    [Fact]
    public async Task Adding_a_student_takes_a_bed()
    {
        await using var db = await TestDatabase.CreateAsync();
        var room = await AddRoomAsync(db, capacity: 2);

        await db.Students.AddAsync(TestDatabase.Student(room.Id));

        var after = Assert.Single(await db.Rooms.ListAsync());
        Assert.Equal(1, after.Occupied);
        Assert.Equal(1, after.FreeBeds);
    }

    [Fact]
    public async Task Cannot_add_a_student_to_a_full_room()
    {
        // The 2018 app saved the student anyway and just skipped the bed count.
        await using var db = await TestDatabase.CreateAsync();
        var room = await AddRoomAsync(db, capacity: 1);
        await db.Students.AddAsync(TestDatabase.Student(room.Id, "USN1"));

        var error = await Assert.ThrowsAsync<HostelRuleException>(
            () => db.Students.AddAsync(TestDatabase.Student(room.Id, "USN2")));
        Assert.Contains("full", error.Message, StringComparison.Ordinal);
        Assert.Single(await db.Students.ListAsync());
    }

    [Fact]
    public async Task Usn_must_be_unique()
    {
        await using var db = await TestDatabase.CreateAsync();
        var room = await AddRoomAsync(db, capacity: 2);
        await db.Students.AddAsync(TestDatabase.Student(room.Id, "4sf22cs001"));

        await Assert.ThrowsAsync<HostelRuleException>(
            () => db.Students.AddAsync(TestDatabase.Student(room.Id, "4SF22CS001")));
    }

    [Theory]
    [InlineData("", "4SF1", "+91 98450 12345", "a@b.edu")]
    [InlineData("Name", "", "+91 98450 12345", "a@b.edu")]
    [InlineData("Name", "4SF1", "call me", "a@b.edu")]
    [InlineData("Name", "4SF1", "+91 98450 12345", "not-an-email")]
    public async Task Every_field_is_checked(string name, string usn, string phone, string email)
    {
        // The 2018 form joined these checks with ||, so one filled field was enough.
        await using var db = await TestDatabase.CreateAsync();
        var room = await AddRoomAsync(db);
        await Assert.ThrowsAsync<HostelRuleException>(
            () => db.Students.AddAsync(new StudentInput(name, usn, phone, email, room.Id, false)));
    }

    [Fact]
    public async Task Student_can_move_to_a_room_with_space()
    {
        await using var db = await TestDatabase.CreateAsync();
        var first = await AddRoomAsync(db, "101");
        var second = await AddRoomAsync(db, "102");
        var id = await db.Students.AddAsync(TestDatabase.Student(first.Id));

        await db.Students.UpdateAsync(id, TestDatabase.Student(second.Id));

        Assert.Equal("102", Assert.Single(await db.Students.ListAsync()).RoomNumber);
        var rooms = await db.Rooms.ListAsync();
        Assert.Equal([1, 0], rooms.Select(r => r.FreeBeds));
    }

    [Fact]
    public async Task Student_cannot_move_into_a_full_room()
    {
        await using var db = await TestDatabase.CreateAsync();
        var first = await AddRoomAsync(db, "101");
        var full = await AddRoomAsync(db, "102");
        var id = await db.Students.AddAsync(TestDatabase.Student(first.Id, "USN1"));
        await db.Students.AddAsync(TestDatabase.Student(full.Id, "USN2"));

        await Assert.ThrowsAsync<HostelRuleException>(() => db.Students.UpdateAsync(id, TestDatabase.Student(full.Id, "USN1")));
    }

    [Fact]
    public async Task Editing_a_student_in_a_full_room_keeps_their_bed()
    {
        await using var db = await TestDatabase.CreateAsync();
        var room = await AddRoomAsync(db, capacity: 1);
        var id = await db.Students.AddAsync(TestDatabase.Student(room.Id, name: "Old Name"));

        await db.Students.UpdateAsync(id, TestDatabase.Student(room.Id, name: "New Name"));

        Assert.Equal("New Name", Assert.Single(await db.Students.ListAsync()).Name);
    }

    [Fact]
    public async Task Removing_a_student_frees_the_bed()
    {
        await using var db = await TestDatabase.CreateAsync();
        var room = await AddRoomAsync(db);
        var id = await db.Students.AddAsync(TestDatabase.Student(room.Id));

        await db.Students.DeleteAsync(id);

        Assert.True(Assert.Single(await db.Rooms.ListAsync()).IsAvailable);
    }

    [Fact]
    public async Task Search_lists_each_student_once()
    {
        // The old student search joined every student with every room.
        await using var db = await TestDatabase.CreateAsync();
        var a = await AddRoomAsync(db, "101");
        var b = await AddRoomAsync(db, "102");
        await db.Students.AddAsync(TestDatabase.Student(a.Id, "USN1", "Diya Nair"));
        await db.Students.AddAsync(TestDatabase.Student(b.Id, "USN2", "Rohan Gowda"));

        var found = Assert.Single(await db.Students.ListAsync("diya"));
        Assert.Equal("101", found.RoomNumber);
        Assert.Single(await db.Students.ListAsync("102"));
    }
}
