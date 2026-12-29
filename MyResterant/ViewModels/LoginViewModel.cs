using System.Windows.Input;
using Models;
using MyResterant;
using Services;

namespace ViewModels;

/// <summary>
/// ViewModel למסך ההתחברות (Login):
/// מאמת משתמש מול SQLite, שומר ב-AppSession.CurrentUser ומנווט למסך ההעדפות
/// </summary>
public class LoginViewModel : BaseViewModel
{
    private readonly IDatabaseService _databaseService;

    private string _username = string.Empty;
    private string _password = string.Empty;
    private string _errorMessage = string.Empty;

    public string Username
    {
        get => _username;
        set
        {
            if (_username != value)
            {
                _username = value;
                OnPropertyChanged();
                ((Command)LoginCommand).ChangeCanExecute();
            }
        }
    }

    public string Password
    {
        get => _password;
        set
        {
            if (_password != value)
            {
                _password = value;
                OnPropertyChanged();
                ((Command)LoginCommand).ChangeCanExecute();
            }
        }
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set
        {
            if (_errorMessage != value)
            {
                _errorMessage = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(HasError));
            }
        }
    }

    public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);

    public ICommand LoginCommand { get; }
    public ICommand NavigateToRegisterCommand { get; }
    public ICommand BackToHomeCommand { get; }

    public LoginViewModel(IDatabaseService databaseService)
    {
        _databaseService = databaseService;
        Title = "כניסה למערכת";

        LoginCommand = new Command(async () => await OnLoginAsync(), CanLogin);
        NavigateToRegisterCommand = new Command(async () => await Shell.Current.GoToAsync("RegisterPage"));
        BackToHomeCommand = new Command(async () => await Shell.Current.GoToAsync("//HomePage"));
    }

    private bool CanLogin()
    {
        return !IsLoading &&
               !string.IsNullOrWhiteSpace(Username) &&
               !string.IsNullOrWhiteSpace(Password);
    }

    private async Task OnLoginAsync()
    {
        if (IsLoading) return;
        ErrorMessage = string.Empty;

        IsLoading = true;
        ((Command)LoginCommand).ChangeCanExecute();

        var user = await _databaseService.ValidateUserAsync(Username.Trim(), Password);

        IsLoading = false;
        ((Command)LoginCommand).ChangeCanExecute();

        if (user == null)
        {
            ErrorMessage = "שם משתמש או סיסמה שגויים.";
            await ShowAlertAsync("שגיאת התחברות", ErrorMessage, "אישור");
            return;
        }

        if (user.IsBlocked)
        {
            ErrorMessage = "חשבון זה נחסם על ידי מנהל המערכת.";
            await ShowAlertAsync("גישה חסומה", ErrorMessage, "אישור");
            return;
        }

        // שמירת המשתמש המחובר ב-AppSession ועדכון הרשאות התפריט
        AppSession.CurrentUser = user;
        if (Shell.Current is AppShell appShell)
        {
            appShell.UpdateMenuByRole();
        }

        await ShowAlertAsync("ברוכים השבים", $"שלום {user.Username}! כעת ניתן לבחור העדפות למסעדה.", "המשך");

        Username = string.Empty;
        Password = string.Empty;

        // מעבר למסך בחירת מיקום והעדפות דירוג
        await Shell.Current.GoToAsync("//PreferencesPage");
    }
}
