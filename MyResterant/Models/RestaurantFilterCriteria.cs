namespace Models;

/// <summary>
/// מודל עזר לא-טבלאי (DTO) לאריזת העדפות החיפוש של המשתמש לפני הפעלת אלגוריתם הדירוג
/// </summary>
public class RestaurantFilterCriteria
{
    /// <summary>
    /// מיקום רצוי ("הכל" או מחרוזת ריקה = ללא סינון מיקום)
    /// </summary>
    public string SelectedLocation { get; set; } = "הכל";

    /// <summary>
    /// האם המשתמש בחר לסנן/להעדיף לפי רמת האוכל
    /// </summary>
    public bool UseFoodPreference { get; set; } = false;

    /// <summary>
    /// דירוג מינימלי מבוקש לאוכל (1 עד 10)
    /// </summary>
    public int MinFoodRating { get; set; } = 6;

    /// <summary>
    /// האם המשתמש בחר לסנן/להעדיף לפי רמת השירות
    /// </summary>
    public bool UseServicePreference { get; set; } = false;

    /// <summary>
    /// דירוג מינימלי מבוקש לשירות (1 עד 10)
    /// </summary>
    public int MinServiceRating { get; set; } = 5;

    /// <summary>
    /// האם המשתמש בחר לסנן/להעדיף לפי רמת המחירים
    /// </summary>
    public bool UsePricePreference { get; set; } = false;

    /// <summary>
    /// דירוג מינימלי מבוקש למחירים (1 עד 10)
    /// </summary>
    public int MinPriceRating { get; set; } = 5;
}
