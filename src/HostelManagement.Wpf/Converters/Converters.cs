using System.Globalization;
using System.Windows;
using System.Windows.Data;
using HostelManagement.Core.Domain;
using HostelManagement.Presentation.ViewModels;

namespace HostelManagement.Wpf.Converters;

/// <summary>true → Collapsed, false → Visible (the opposite of BooleanToVisibilityConverter).</summary>
public sealed class InverseBoolToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is true ? Visibility.Collapsed : Visibility.Visible;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}

/// <summary>null → Collapsed, anything else → Visible.</summary>
public sealed class NotNullToVisibilityConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object parameter, CultureInfo culture) =>
        value is null ? Visibility.Collapsed : Visibility.Visible;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}

/// <summary>RoomType → "AC" / "Non-AC".</summary>
public sealed class RoomTypeLabelConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is RoomType type ? Labels.RoomTypeName(type) : "";

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}

/// <summary>Month number → month name.</summary>
public sealed class MonthNameConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is int month and >= 1 and <= 12 ? Labels.Month(month) : "";

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}

/// <summary>Rupee amount → "₹4,500" with the PC's digit grouping (e.g. ₹1,00,000 in en-IN).</summary>
public sealed class RupeesConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not decimal amount)
        {
            return "";
        }

        var format = decimal.Truncate(amount) == amount ? "N0" : "N2";
        return "₹" + amount.ToString(format, CultureInfo.CurrentCulture);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}

/// <summary>Occupancy 0–1 → "68%".</summary>
public sealed class PercentConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is double fraction ? fraction.ToString("P0", CultureInfo.CurrentCulture) : "";

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}

/// <summary>true → false and false → true, e.g. to disable a button while busy.</summary>
public sealed class InverseBoolConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) => value is not true;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => value is not true;
}

/// <summary>PageIcon → glyph in the Segoe Fluent Icons font, for the left-hand menu.</summary>
public sealed class PageGlyphConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) => value switch
    {
        PageIcon.Dashboard => "\uE80F",
        PageIcon.Rooms => "\uE825",
        PageIcon.Students => "\uE716",
        PageIcon.Mess => "\uE719",
        _ => "",
    };

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
