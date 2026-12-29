using SQLite;

namespace Models;

/// <summary>
/// מודל טבלאי לשמירת היסטוריית החיפושים של כל משתמש רשום (עבור HistoryPage)
/// </summary>
[Table("SearchHistories")]
public class SearchHistory
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    /// <summary>
    /// מפתח זר המפנה למשתמש שביצע את החיפוש בטבלת Users
    /// </summary>
    [Indexed, NotNull]
    public int UserId { get; set; }

    public string SelectedLocation { get; set; } = "הכל";

    public bool UseFoodPreference { get; set; }
    public int MinFoodRating { get; set; }

    public bool UseServicePreference { get; set; }
    public int MinServiceRating { get; set; }

    public bool UsePricePreference { get; set; }
    public int MinPriceRating { get; set; }

    public int ResultsCount { get; set; }

    public DateTime SearchedAt { get; set; } = DateTime.Now;

    // --- מאפיינים מחושבים לתצוגה בלבד ---

    [Ignore]
    public string DateDisplay => SearchedAt.ToString("dd/MM/yyyy HH:mm");

    [Ignore]
    public string CriteriaSummary
    {
        get
        {
            var parts = new List<string>();
            if (!string.IsNullOrWhiteSpace(SelectedLocation) && SelectedLocation != "הכל")
                parts.Add($"מיקום: {SelectedLocation}");
            else
                parts.Add("מיקום: הכל");

            if (UseFoodPreference) parts.Add($"אוכל {MinFoodRating}+");
            if (UseServicePreference) parts.Add($"שירות {MinServiceRating}+");
            if (UsePricePreference) parts.Add($"מחיר {MinPriceRating}+");

            if (!UseFoodPreference && !UseServicePreference && !UsePricePreference)
                parts.Add("ללא סינון קטגוריות");

            return string.Join("  |  ", parts);
        }
    }
}
