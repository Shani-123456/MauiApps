using SQLite;

namespace MyResterant;

/// <summary>
/// קבועי תצורה מרכזיים עבור בסיס הנתונים המקומי SQLite
/// </summary>
public static class Constants
{
    /// <summary>
    /// שם קובץ מסד הנתונים המקומי של האפליקציה
    /// </summary>
    public const string DatabaseFilename = "MyResterant.db3";

    /// <summary>
    /// דגלי פתיחת החיבור למסד הנתונים:
    /// ReadWrite - קריאה וכתיבה
    /// Create - יצירת הקובץ אוטומטית אם אינו קיים
    /// SharedCache - תמיכה בגישה מקבילית בטוחה
    /// </summary>
    public const SQLiteOpenFlags Flags =
        SQLiteOpenFlags.ReadWrite |
        SQLiteOpenFlags.Create |
        SQLiteOpenFlags.SharedCache;

    /// <summary>
    /// הנתיב התקני והמאובטח לקובץ מסד הנתונים בתיקיית האפליקציה בכל מערכת הפעלה
    /// </summary>
    public static string DatabasePath =>
        Path.Combine(FileSystem.AppDataDirectory, DatabaseFilename);
}
