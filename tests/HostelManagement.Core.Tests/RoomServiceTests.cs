using HostelManagement.Core.Domain;
using HostelManagement.Core.Services;

namespace HostelManagement.Core.Tests;

public class RoomServiceTests
{
    private static RoomInput Room(string number = "101", int capacity = 2) =>
        new(number, RoomType.NonAc, capacity, 4500, "Ground floor");

    [Fact]
    public async Task Added_room_starts_empty_and_available()
    {
        await using var db = await TestDatabase.CreateAsync();
        var room = await db.Rooms.AddAsync(Room(capacity: 3));

        Assert.Equal(0, room.Occupied);
        Assert.Equal(3, room.FreeBeds);
        Assert.True(room.IsAvailable);
    }

    [Theory]
    [InlineData("", 2, "Room number is required.")]
    [InlineData("101", 0, "Number of beds must be at least 1.")]
    public async Task Rejects_incomplete_room(string number, int capacity, string message)
    {
        await using var db = await TestDatabase.CreateAsync();
        var error = await Assert.ThrowsAsync<HostelRuleException>(() => db.Rooms.AddAsync(Room(number, capacity)));
        Assert.Equal(message, error.Message);
    }

    [Fact]
    public async Task Room_numbers_are_unique_ignoring_case()
    {
        await using var db = await TestDatabase.CreateAsync();
        await db.Rooms.AddAsync(Room("B-12"));
        await Assert.ThrowsAsync<HostelRuleException>(() => db.Rooms.AddAsync(Room("b-12")));
    }

    [Fact]
    public async Task Cannot_shrink_room_below_its_occupants()
    {
        await using var db = await TestDatabase.CreateAsync();
        var room = await db.Rooms.AddAsync(Room(capacity: 3));
        await db.Students.AddAsync(TestDatabase.Student(room.Id, "USN1"));
        await db.Students.AddAsync(TestDatabase.Student(room.Id, "USN2"));

        await Assert.ThrowsAsync<HostelRuleException>(() => db.Rooms.UpdateAsync(room.Id, Room(capacity: 1)));

        await db.Rooms.UpdateAsync(room.Id, Room(capacity: 2));
        var updated = Assert.Single(await db.Rooms.ListAsync());
        Assert.Equal(0, updated.FreeBeds);
    }

    [Fact]
    public async Task Deleting_an_occupied_room_is_refused_and_keeps_the_students()
    {
        await using var db = await TestDatabase.CreateAsync();
        var room = await db.Rooms.AddAsync(Room());
        await db.Students.AddAsync(TestDatabase.Student(room.Id));

        await Assert.ThrowsAsync<HostelRuleException>(() => db.Rooms.DeleteAsync(room.Id));
        Assert.Single(await db.Students.ListAsync());
    }

    [Fact]
    public async Task Deleting_an_empty_room_works()
    {
        await using var db = await TestDatabase.CreateAsync();
        var room = await db.Rooms.AddAsync(Room());
        await db.Rooms.DeleteAsync(room.Id);
        Assert.Empty(await db.Rooms.ListAsync());
    }

    [Fact]
    public async Task Lists_room_numbers_in_natural_order()
    {
        await using var db = await TestDatabase.CreateAsync();
        foreach (var number in new[] { "10", "2", "101", "1" })
        {
            await db.Rooms.AddAsync(Room(number));
        }

        var numbers = (await db.Rooms.ListAsync()).Select(r => r.Number);
        Assert.Equal(["1", "2", "10", "101"], numbers);
    }

    [Theory]
    [InlineData("%")]
    [InlineData("_")]
    [InlineData("' OR 1=1 --")]
    public async Task Search_treats_typed_text_literally(string search)
    {
        // The 2018 search boxes pasted this text straight into SQL.
        await using var db = await TestDatabase.CreateAsync();
        await db.Rooms.AddAsync(Room("101"));
        Assert.Empty(await db.Rooms.ListAsync(search));
    }

    [Fact]
    public async Task Search_matches_part_of_number_or_description()
    {
        await using var db = await TestDatabase.CreateAsync();
        await db.Rooms.AddAsync(new RoomInput("101", RoomType.Ac, 2, 7000, "Balcony"));
        await db.Rooms.AddAsync(new RoomInput("202", RoomType.NonAc, 2, 4000, "Garden side"));

        Assert.Equal("101", Assert.Single(await db.Rooms.ListAsync("01")).Number);
        Assert.Equal("202", Assert.Single(await db.Rooms.ListAsync("garden")).Number);
    }

    [Fact]
    public async Task Only_available_filter_hides_full_rooms()
    {
        await using var db = await TestDatabase.CreateAsync();
        var full = await db.Rooms.AddAsync(Room("101", capacity: 1));
        await db.Rooms.AddAsync(Room("102", capacity: 1));
        await db.Students.AddAsync(TestDatabase.Student(full.Id));

        Assert.Equal("102", Assert.Single(await db.Rooms.ListAsync(onlyAvailable: true)).Number);
    }

    [Fact]
    public async Task Rent_keeps_paise()
    {
        await using var db = await TestDatabase.CreateAsync();
        await db.Rooms.AddAsync(new RoomInput("1", RoomType.Ac, 1, 4999.50m, null));
        Assert.Equal(4999.50m, Assert.Single(await db.Rooms.ListAsync()).MonthlyRent);
    }
}
