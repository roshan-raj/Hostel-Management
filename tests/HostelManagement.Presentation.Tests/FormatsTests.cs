using System.Globalization;
using HostelManagement.Presentation.ViewModels;

namespace HostelManagement.Presentation.Tests;

public class FormatsTests
{
    [Theory]
    [InlineData("4500", "₹4,500")]
    [InlineData("4500.5", "₹4,500.50")]
    [InlineData("0", "₹0")]
    public void Rupees_hides_paise_only_when_there_are_none(string amount, string expected)
    {
        var previous = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        try
        {
            Assert.Equal(expected, Formats.Rupees(decimal.Parse(amount, CultureInfo.InvariantCulture)));
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }
}
