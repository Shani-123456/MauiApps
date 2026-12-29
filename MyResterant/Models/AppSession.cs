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

            return CurrentUser.Role == "Admin" ? UserRole.Admin : UserRole.Customer;
        }
    }

    public static bool IsGuest => CurrentRole == UserRole.Guest;

    public static bool IsLoggedIn => CurrentUser != null;

    public static bool IsAdmin => CurrentRole == UserRole.Admin;

    /// <summary>
    /// תיאור רמת ההרשאה הנוכחית לתצוגה בעברית
    /// </summary>
    public static string CurrentRoleDisplay => CurrentRole switch
    {
        UserRole.Admin => "מנהל מערכת",
        UserRole.Customer => "משתמש רשום",
        _ => "אורח"
    };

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
        return routeName switch
        {
            // מסכים פתוחים לכל (אורח, משתמש רשום, מנהל)
            "WelcomePage" or "HomePage" or "RegisterPage" or "LoginPage" or
            "AddRatingPage" or "AboutPage" or "ContactPage"
                => HasPermission(UserRole.Guest),

            // מסכים למשתמש רשום ולמנהל בלבד
            "PreferencesPage" or "ResultsPage" or "HistoryPage" or "UpdateProfilePage"
                => HasPermission(UserRole.Customer),

            // מסכים למנהל מערכת בלבד
            "AdminPage"
                => HasPermission(UserRole.Admin),

            _ => false
        };
    }

    /// <summary>
    /// שמירת העדפות הדירוג והמיקום שנבחרו במסך ההעדפות לצורך תצוגת 10 המסעדות במסך התוצאות
    /// </summary>
    public static RestaurantFilterCriteria CurrentPreferences { get; set; } = new RestaurantFilterCriteria();
}
