using System.Globalization;

namespace HostelManagement.Presentation.ViewModels;

/// <summary>Number formats shared by both apps' screens.</summary>
public static class Formats
{
    /// <summary>"₹4,500", or "₹4,500.50" when there are paise, with the computer's digit grouping.</summary>
    public static string Rupees(decimal amount)
    {
        var format = decimal.Truncate(amount) == amount ? "N0" : "N2";
        return "₹" + amount.ToString(format, CultureInfo.CurrentCulture);
    }
}
