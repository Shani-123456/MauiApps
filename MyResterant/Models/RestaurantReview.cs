using SQLite;

namespace Models;

/// <summary>
/// מודל טבלאי לדירוג בודד של מסעדה - מקושר לטבלת Restaurants באמצעות מפתח זר (RestaurantId)
/// </summary>
[Table("RestaurantReviews")]
public class RestaurantReview
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    /// <summary>
    /// מפתח זר המפנה למסעדה בטבלת Restaurants
    /// </summary>
    [Indexed, NotNull]
    public int RestaurantId { get; set; }

    /// <summary>
    /// מזהה המשתמש שדירג (0 אם אורח)
    /// </summary>
    [Indexed]
    public int UserId { get; set; }

    public int FoodScore { get; set; }

    public int ServiceScore { get; set; }

    public int PriceScore { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
