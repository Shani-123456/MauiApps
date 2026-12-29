using System.Globalization;

namespace Converters;

/// <summary>
/// ממיר ערכים הממיר ציון מסעדה (1 עד 10) להערכה מילולית בעברית או לצבע תגית (בעזרת ConverterParameter='Color')
/// </summary>
public class RatingToGradeConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        double rating = value is double d ? d : (value is int i ? i : 0);

        // אם הועבר פרמטר Color נחזיר צבע תצוגה מתאים
        if (parameter is string p && p.Equals("Color", StringComparison.OrdinalIgnoreCase))
        {
            if (rating >= 8.5) return Color.FromArgb("#2E7D32"); // ירוק - מצוין
            if (rating >= 6.5) return Color.FromArgb("#1976D2"); // כחול - טוב מאוד
            if (rating >= 4.5) return Color.FromArgb("#ED6C02"); // כתום - בינוני
            return Color.FromArgb("#D32F2F");                    // אדום - נמוך
        }

        // אחרת נחזיר הערכה מילולית
        if (rating >= 8.5) return "מצוין";
        if (rating >= 7.0) return "טוב מאוד";
        if (rating >= 5.5) return "טוב";
        if (rating >= 4.0) return "בינוני";
        return "נמוך";
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
