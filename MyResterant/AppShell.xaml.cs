using Models;
using Views;

namespace MyResterant;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // רישום נתיבי ניווט פנימיים עבור המסכים הנפתחים ממסך הבית
        Routing.RegisterRoute("RegisterPage", typeof(RegisterPage));
        Routing.RegisterRoute("LoginPage", typeof(LoginPage));
        Routing.RegisterRoute("AddRatingPage", typeof(AddRatingPage));

        UpdateMenuByRole();
    }

    /// <summary>
    /// עדכון נראות המסכים בתפריט הצד בהתאם לשלוש רמות ההרשאה:
    /// 1. אורח - מסך בית, הרשמה, התחברות, הוספת דירוג, אודות, צור קשר
    /// 2. משתמש רשום - גישה גם להעדפות, 10 המסעדות המומלצות (ResultsPage), היסטוריה (HistoryPage) ועדכון פרופיל
    /// 3. מנהל (Admin) - גישה מלאה כולל מסך ניהול המערכת (AdminPage)
    /// </summary>
    public void UpdateMenuByRole()
    {
        PreferencesFlyoutItem.FlyoutItemIsVisible = AppSession.CanAccessScreen("PreferencesPage");
        ResultsFlyoutItem.FlyoutItemIsVisible = AppSession.CanAccessScreen("ResultsPage");
        HistoryFlyoutItem.FlyoutItemIsVisible = AppSession.CanAccessScreen("HistoryPage");
        UpdateProfileFlyoutItem.FlyoutItemIsVisible = AppSession.CanAccessScreen("UpdateProfilePage");
        AdminFlyoutItem.FlyoutItemIsVisible = AppSession.CanAccessScreen("AdminPage");
        LogoutMenuItem.IsEnabled = AppSession.IsLoggedIn;
    }

    /// <summary>
    /// התנתקות מהחשבון, איפוס ה-Session וחזרה למסך הפתיחה (WelcomePage)
    /// </summary>
    private async void OnLogoutMenuItemClicked(object? sender, EventArgs e)
    {
        AppSession.CurrentUser = null;
        AppSession.CurrentPreferences = new RestaurantFilterCriteria();

        UpdateMenuByRole();
        FlyoutIsPresented = false;

        await DisplayAlertAsync("התנתקות", "התנתקת מהמערכת בהצלחה.", "אישור");
        await GoToAsync("//WelcomePage");
    }
}
