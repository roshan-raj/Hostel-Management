using HostelManagement.Core.Services;

namespace HostelManagement.Core.Tests;

public class MessServiceTests
{
    [Fact]
    public async Task Lists_newest_month_first_in_date_order()
    {
        await using var db = await TestDatabase.CreateAsync();
        await db.Mess.AddAsync(new MessExpenseInput("Rice", 1, 100, 2026, 4));
        await db.Mess.AddAsync(new MessExpenseInput("Milk", 1, 100, 2026, 12));
        await db.Mess.AddAsync(new MessExpenseInput("Dal", 1, 100, 2026, 1));

        var months = (await db.Mess.ListAsync()).Select(e => e.Month);
        Assert.Equal([12, 4, 1], months);
    }

    [Fact]
    public async Task Month_total_adds_up_only_that_month()
    {
        await using var db = await TestDatabase.CreateAsync();
        await db.Mess.AddAsync(new MessExpenseInput("Rice", 6, 8400.50m, 2026, 12));
        await db.Mess.AddAsync(new MessExpenseInput("Milk", 240, 13200, 2026, 12));
        await db.Mess.AddAsync(new MessExpenseInput("Milk", 250, 13750, 2026, 11));

        Assert.Equal(21600.50m, await db.Mess.MonthTotalAsync(2026, 12));
    }

    [Theory]
    [InlineData("", 1, 10, 2026, 1)]
    [InlineData("Rice", 0, 10, 2026, 1)]
    [InlineData("Rice", 1, -1, 2026, 1)]
    [InlineData("Rice", 1, 10, 2026, 13)]
    [InlineData("Rice", 1, 10, 1999, 1)]
    public async Task Rejects_bad_input(string item, int quantity, int price, int year, int month)
    {
        await using var db = await TestDatabase.CreateAsync();
        await Assert.ThrowsAsync<HostelRuleException>(
            () => db.Mess.AddAsync(new MessExpenseInput(item, quantity, price, year, month)));
    }

    [Fact]
    public async Task Can_edit_and_delete_an_expense()
    {
        await using var db = await TestDatabase.CreateAsync();
        var id = await db.Mess.AddAsync(new MessExpenseInput("Rice", 1, 100, 2026, 12));

        await db.Mess.UpdateAsync(id, new MessExpenseInput("Basmati rice", 2, 250, 2026, 12));
        Assert.Equal("Basmati rice", Assert.Single(await db.Mess.ListAsync()).ItemName);

        await db.Mess.DeleteAsync(id);
        Assert.Empty(await db.Mess.ListAsync());
    }
}
