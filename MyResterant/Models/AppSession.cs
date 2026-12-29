namespace Models;

/// <summary>
/// מודל עזר לא-טבלאי השומר בזיכרון את פרטי המשתמש המחובר,
/// את רמת ההרשאה הנוכחית ומספק מתודות לבקרת גישה למסכים ושירותים
/// </summary>
public static class AppSession
{
    /// <summary>
    /// אובייקט המשתמש המחובר כרגע (או null אם המשתמש הוא אורח)
    /// </summary>
    public static User? CurrentUser { get; set; }

    /// <summary>
    /// רמת ההרשאה הנוכחית של המשתמש (Guest / Customer / Admin)
    /// </summary>
    public static UserRole CurrentRole
    {
        get
        {
            if (CurrentUser == null)
                return UserRole.Guest;

            if (CurrentUser.Role == "Admin")
                return UserRole.Admin;

            return UserRole.Customer;
        }
    }

    public static bool IsGuest => CurrentRole == UserRole.Guest;

    public static bool IsLoggedIn => CurrentUser != null;

    public static bool IsAdmin => CurrentRole == UserRole.Admin;

    /// <summary>
    /// תיאור רמת ההרשאה הנוכחית לתצוגה בעברית
    /// </summary>
    public static string CurrentRoleDisplay
    {
        get
        {
            if (CurrentRole == UserRole.Admin)
                return "מנהל מערכת";

            if (CurrentRole == UserRole.Customer)
                return "משתמש רשום";

            return "אורח";
        }
    }

    /// <summary>
    /// בדיקת בקרת גישה כללית: האם רמת ההרשאה של המשתמש הנוכחי מספיקה לרמה הנדרשת
    /// </summary>
    public static bool HasPermission(UserRole requiredRole)
    {
        return CurrentRole >= requiredRole;
    }

    /// <summary>
    /// בדיקת בקרת גישה למסך לפי שם המסך (Route)
    /// </summary>
    public static bool CanAccessScreen(string routeName)
    {
        // מסכים פתוחים לכל (אורח, משתמש רשום, מנהל)
        if (routeName == "WelcomePage" ||
            routeName == "HomePage" ||
            routeName == "RegisterPage" ||
            routeName == "LoginPage" ||
            routeName == "AddRatingPage" ||
            routeName == "AboutPage" ||
            routeName == "ContactPage")
        {
            return HasPermission(UserRole.Guest);
        }

        // מסכים למשתמש רשום ולמנהל בלבד
        if (routeName == "PreferencesPage" ||
            routeName == "ResultsPage" ||
            routeName == "HistoryPage" ||
            routeName == "UpdateProfilePage")
        {
            return HasPermission(UserRole.Customer);
        }

        // מסכים למנהל מערכת בלבד
        if (routeName == "AdminPage")
        {
            return HasPermission(UserRole.Admin);
        }

        return false;
    }

    /// <summary>
    /// שמירת העדפות הדירוג והמיקום שנבחרו במסך ההעדפות לצורך תצוגת 10 המסעדות במסך התוצאות
    /// </summary>
    public static RestaurantFilterCriteria CurrentPreferences { get; set; } = new RestaurantFilterCriteria();
}
