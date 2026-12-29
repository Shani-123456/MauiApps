using System.Windows.Input;
using Models;

namespace ViewModels;

/// <summary>
/// ViewModel למסך הבית הראשי (Home) הכולל את 3 האפשרויות:
/// 1. הרשמה לאתר
/// 2. כניסה ממשתמש קיים
/// 3. הוספת דירוג מסעדה
/// </summary>
public class HomeViewModel : BaseViewModel
{
    private string _sessionStatusText = "מצב נוכחי: אורח";

    public string SessionStatusText
    {
        get => _sessionStatusText;
        set
        {
            if (_sessionStatusText != value)
            {
                _sessionStatusText = value;
                OnPropertyChanged();
            }
        }
    }

    public ICommand NavigateToRegisterCommand { get; }
    public ICommand NavigateToLoginCommand { get; }
    public ICommand NavigateToAddRatingCommand { get; }

    public HomeViewModel()
    {
        Title = "מסך הבית";

        NavigateToRegisterCommand = new Command(async () => await Shell.Current.GoToAsync("RegisterPage"));
        NavigateToLoginCommand = new Command(async () => await Shell.Current.GoToAsync("LoginPage"));
        NavigateToAddRatingCommand = new Command(async () => await Shell.Current.GoToAsync("AddRatingPage"));

        RefreshSessionState();
    }

    public void RefreshSessionState()
    {
        if (AppSession.CurrentUser != null)
        {
            SessionStatusText = $"מחובר כ: {AppSession.CurrentUser.Username} ({AppSession.CurrentRoleDisplay})";
        }
        else
        {
            SessionStatusText = "מצב נוכחי: אורח (ניתן להירשם, להתחבר או להוסיף דירוג מסעדה)";
        }
    }
}
