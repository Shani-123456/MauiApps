using SQLite;

namespace Models;

/// <summary>
/// מודל טבלאי המייצג משתמש רשום או מנהל במערכת
/// </summary>
[Table("Users")]
public class User
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Unique, NotNull]
    public string Username { get; set; } = string.Empty;

    [NotNull]
    public string Password { get; set; } = string.Empty;

    [NotNull]
    public string Email { get; set; } = string.Empty;

    [NotNull]
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// תפקיד המשתמש לצורך רמות הרשאה: "Customer" (משתמש רשום) או "Admin" (מנהל)
    /// </summary>
    [NotNull]
    public string Role { get; set; } = "Customer";

    /// <summary>
    /// האם המשתמש נחסם ע"י מנהל המערכת
    /// </summary>
    public bool IsBlocked { get; set; } = false;

    /// <summary>
    /// תאריך יצירת החשבון
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // --- מאפיינים מחושבים לתצוגה בלבד (אינם נשמרים בעמודות הטבלה) ---

    [Ignore]
    public string RoleDisplay => Role == "Admin" ? "מנהל" : "משתמש רשום";

    [Ignore]
    public string StatusText => IsBlocked ? "חסום" : "פעיל";
}
