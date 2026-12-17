namespace HostelManagement.Core.Domain;

/// <summary>Something bought for the mess (kitchen), booked against a month.</summary>
public class MessExpense
{
    public int Id { get; set; }

    public string ItemName { get; set; } = "";

    public int Quantity { get; set; }

    /// <summary>Total amount paid for the item, in rupees.</summary>
    public decimal TotalPrice { get; set; }

    /// <summary>Calendar year the purchase is booked against, e.g. 2026.</summary>
    public int Year { get; set; }

    /// <summary>Month the purchase is booked against, 1 (January) to 12 (December).</summary>
    public int Month { get; set; }
}
