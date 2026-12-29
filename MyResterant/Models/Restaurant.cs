using SQLite;

namespace Models;

/// <summary>
/// מודל טבלאי המייצג מסעדה ואת דירוגי האוכל, השירות והמחיר שלה (1 עד 10)
/// 1 = אוכל לא טוב / שירות רע / מחיר יקר מאוד
/// 10 = אוכל מעולה / שירות מעולה / מחיר משתלם מאוד
/// </summary>
[Table("Restaurants")]
public class Restaurant
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed, NotNull]
    public string Name { get; set; } = string.Empty;

    [Indexed, NotNull]
    public string Location { get; set; } = string.Empty;

    public double FoodRating { get; set; }

    public double ServiceRating { get; set; }

    public double PriceRating { get; set; }

    public int RatingsCount { get; set; } = 1;

    /// <summary>
    /// מזהה המשתמש שהוסיף את המסעדה (0 במקרה של אורח או נתוני פתיחה)
    /// </summary>
    [Indexed]
    public int AddedByUserId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // --- מאפיינים מחושבים לתצוגה ודירוג בלבד ---

    /// <summary>
    /// ממוצע כללי של שלושת הדירוגים
    /// </summary>
    [Ignore]
    public double AverageRating => Math.Round((FoodRating + ServiceRating + PriceRating) / 3.0, 1);

    /// <summary>
    /// ציון התאמה מחושב ע"י אלגוריתם ההמלצות בהתאם להעדפות המשתמש
    /// </summary>
    [Ignore]
    public double MatchScore { get; set; }

    /// <summary>
    /// מיקום ברשימת 10 המומלצות (1 עד 10)
    /// </summary>
    [Ignore]
    public int RankPosition { get; set; }

    [Ignore]
    public string RatingsSummary =>
        $"אוכל: {FoodRating:0.0}  |  שירות: {ServiceRating:0.0}  |  מחיר: {PriceRating:0.0}";

    [Ignore]
    public string RankDisplay => RankPosition > 0 ? $"#{RankPosition}" : string.Empty;
}
