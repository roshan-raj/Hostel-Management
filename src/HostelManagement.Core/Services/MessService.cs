using HostelManagement.Core.Data;
using HostelManagement.Core.Domain;
using Microsoft.EntityFrameworkCore;

namespace HostelManagement.Core.Services;

/// <summary>Records what is bought for the mess and totals it by month.</summary>
public sealed class MessService(IDbContextFactory<HostelDbContext> dbFactory)
{
    /// <summary>Expenses, newest month first, optionally for one month or matching an item name.</summary>
    public async Task<IReadOnlyList<MessExpense>> ListAsync(int? year = null, int? month = null, string? search = null, CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        var query = db.MessExpenses.AsNoTracking();

        if (year is not null)
        {
            query = query.Where(e => e.Year == year);
        }

        if (month is not null)
        {
            query = query.Where(e => e.Month == month);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = Search.ContainsPattern(search);
            query = query.Where(e => EF.Functions.Like(e.ItemName, pattern, Search.EscapeCharacter));
        }

        // Months are numbers now, so they sort by date (the old app stored month
        // names as text and listed April before January).
        return await query
            .OrderByDescending(e => e.Year)
            .ThenByDescending(e => e.Month)
            .ThenBy(e => e.ItemName)
            .ToListAsync(ct);
    }

    /// <summary>Total spent on the mess in one month, in rupees.</summary>
    public async Task<decimal> MonthTotalAsync(int year, int month, CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        // Summed in memory: amounts are stored as paise, and a month has few rows.
        var amounts = await db.MessExpenses
            .Where(e => e.Year == year && e.Month == month)
            .Select(e => e.TotalPrice)
            .ToListAsync(ct);
        return amounts.Sum();
    }

    public async Task<int> AddAsync(MessExpenseInput input, CancellationToken ct = default)
    {
        var clean = Validate(input);
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        var expense = new MessExpense();
        Apply(expense, clean);
        db.MessExpenses.Add(expense);
        await db.SaveChangesAsync(ct);
        return expense.Id;
    }

    public async Task UpdateAsync(int expenseId, MessExpenseInput input, CancellationToken ct = default)
    {
        var clean = Validate(input);
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        var expense = await db.MessExpenses.SingleOrDefaultAsync(e => e.Id == expenseId, ct)
            ?? throw new HostelRuleException("That expense no longer exists.");
        Apply(expense, clean);
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int expenseId, CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        await db.MessExpenses.Where(e => e.Id == expenseId).ExecuteDeleteAsync(ct);
    }

    private static void Apply(MessExpense expense, MessExpenseInput input)
    {
        expense.ItemName = input.ItemName;
        expense.Quantity = input.Quantity;
        expense.TotalPrice = input.TotalPrice;
        expense.Year = input.Year;
        expense.Month = input.Month;
    }

    private static MessExpenseInput Validate(MessExpenseInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        if (input.Month is < 1 or > 12)
        {
            throw new HostelRuleException("Pick a month.");
        }

        if (input.Year is < 2000 or > 2100)
        {
            throw new HostelRuleException("Year must be between 2000 and 2100.");
        }

        return input with
        {
            ItemName = Check.Required(input.ItemName, "Item", 100),
            Quantity = Check.AtLeast(input.Quantity, 1, "Quantity"),
            TotalPrice = Check.NotNegative(input.TotalPrice, "Total price"),
        };
    }
}
