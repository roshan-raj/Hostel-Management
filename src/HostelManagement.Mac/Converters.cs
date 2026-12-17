using System.Globalization;
using Avalonia;
using Avalonia.Data.Converters;
using Avalonia.Media;
using HostelManagement.Core.Domain;
using HostelManagement.Presentation.ViewModels;

namespace HostelManagement.Mac.Converters;

/// <summary>Rupee amount → "₹4,500" with the Mac's digit grouping (e.g. ₹1,00,000 in en-IN).</summary>
public sealed class RupeesConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is decimal amount ? Formats.Rupees(amount) : "";

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}

/// <summary>Occupancy 0–1 → "68%".</summary>
public sealed class PercentConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is double fraction ? fraction.ToString("P0", CultureInfo.CurrentCulture) : "";

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}

/// <summary>RoomType → "AC" / "Non-AC".</summary>
public sealed class RoomTypeLabelConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is RoomType type ? Labels.RoomTypeName(type) : "";

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}

/// <summary>Month number → month name.</summary>
public sealed class MonthNameConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is int month and >= 1 and <= 12 ? Labels.Month(month) : "";

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}

/// <summary>PageIcon → the matching line icon from Themes/Icons.axaml.</summary>
public sealed class PageIconConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var key = value is PageIcon icon ? $"Icon{icon}" : null;
        return key is not null && Application.Current?.TryGetResource(key, null, out var geometry) == true
            ? geometry as Geometry
            : null;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
