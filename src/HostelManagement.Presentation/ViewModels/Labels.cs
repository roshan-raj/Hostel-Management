using System.Globalization;
using HostelManagement.Core.Domain;

namespace HostelManagement.Presentation.ViewModels;

/// <summary>Display text for values used in several screens.</summary>
public static class Labels
{
    public static string RoomTypeName(RoomType type) => type == RoomType.Ac ? "AC" : "Non-AC";

    public static string Month(int month) =>
        CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(month);

    public static IReadOnlyList<Choice<RoomType>> RoomTypes { get; } =
    [
        new(RoomType.NonAc, RoomTypeName(RoomType.NonAc)),
        new(RoomType.Ac, RoomTypeName(RoomType.Ac)),
    ];

    public static IReadOnlyList<Choice<int>> Months { get; } =
        [.. Enumerable.Range(1, 12).Select(m => new Choice<int>(m, Month(m)))];
}
