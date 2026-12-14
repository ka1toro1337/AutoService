
using System.Globalization;
using System.Windows.Data;

namespace AutoService.WPF.Converters;

public class NavigationKeyToBooleanConverter : IMultiValueConverter
{
    public object Convert(
        object[] values,
        Type targetType,
        object parameter,
        CultureInfo culture)
    {
        if (values.Length < 2)
            return false;

        string? activeKey = values[0]?.ToString();
        string? buttonKey = values[1]?.ToString();

        return !string.IsNullOrEmpty(activeKey)
               && activeKey == buttonKey;
    }

    public object[] ConvertBack(
        object value,
        Type[] targetTypes,
        object parameter,
        CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
