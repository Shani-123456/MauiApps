using System.Globalization;

namespace Converters;

/// <summary>
/// ממיר ערכים שהופך ערך בוליאני (true -> false ולהפך) לצורך שימוש ב-XAML
/// </summary>
public class InverseBoolConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool boolValue)
            return !boolValue;

        return false;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool boolValue)
            return !boolValue;

        return false;
    }
}
