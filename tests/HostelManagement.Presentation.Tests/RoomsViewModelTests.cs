using HostelManagement.Core.Domain;
using HostelManagement.Core.Services;
using HostelManagement.Core.Tests;
using HostelManagement.Presentation.ViewModels;

namespace HostelManagement.Presentation.Tests;

public class RoomsViewModelTests
{
    private static async Task<RoomsViewModel> LoadedAsync(TestDatabase db, bool confirm = true)
    {
        var page = new RoomsViewModel(db.Rooms, new FakeDialogs(confirm));
        await page.LoadAsync();
        return page;
    }

    [Fact]
    public async Task Adding_a_room_closes_the_editor_and_lists_it()
    {
        await using var db = await TestDatabase.CreateAsync();
        var page = await LoadedAsync(db);

        page.NewRoomCommand.Execute(null);
        page.RoomNumber = "101";
        page.CapacityText = "3";
        page.RentText = "4500";
        await page.SaveCommand.ExecuteAsync(null);

        Assert.False(page.IsEditorOpen);
        Assert.False(page.HasError);
        Assert.Equal("Room 101 added.", page.StatusMessage);
        var room = Assert.Single(page.Rooms);
        Assert.Equal(3, room.Capacity);
        Assert.Equal(4500m, room.MonthlyRent);
    }

    [Fact]
    public async Task A_bad_bed_count_shows_an_error_and_keeps_the_editor_open()
    {
        await using var db = await TestDatabase.CreateAsync();
        var page = await LoadedAsync(db);

        page.NewRoomCommand.Execute(null);
        page.RoomNumber = "101";
        page.CapacityText = "lots";
        page.RentText = "4500";
        await page.SaveCommand.ExecuteAsync(null);

        Assert.True(page.IsEditorOpen);
        Assert.True(page.HasError);
        Assert.Empty(page.Rooms);
    }

    [Fact]
    public async Task Picking_a_room_fills_the_editor()
    {
        await using var db = await TestDatabase.CreateAsync();
        await db.Rooms.AddAsync(new RoomInput("201", RoomType.Ac, 2, 7500m, "First floor"));
        var page = await LoadedAsync(db);

        page.SelectedRoom = page.Rooms[0];

        Assert.True(page.IsEditorOpen);
        Assert.True(page.IsExistingRoom);
        Assert.Equal("201", page.RoomNumber);
        Assert.Equal(RoomType.Ac, page.SelectedType.Value);
        Assert.Equal("Nobody lives here yet.", page.OccupancyNote);
    }

    [Theory]
    [InlineData(false, 1)]
    [InlineData(true, 0)]
    public async Task Delete_asks_first_and_only_deletes_on_yes(bool confirm, int roomsLeft)
    {
        await using var db = await TestDatabase.CreateAsync();
        await db.Rooms.AddAsync(new RoomInput("301", RoomType.NonAc, 4, 4000m, null));
        var page = await LoadedAsync(db, confirm);
        page.SelectedRoom = page.Rooms[0];

        await page.DeleteCommand.ExecuteAsync(null);

        Assert.Equal(roomsLeft, (await db.Rooms.ListAsync()).Count);
    }
}
