using System.Windows.Input;
using Models;
using Services;

namespace ViewModels;

/// <summary>
/// ViewModel למסך פרופיל ועדכון פרטים (UpdateProfilePage):
/// מאפשר למשתמש רשום לעדכן שם משתמש, שם מלא, אימייל וסיסמה
/// </summary>
public class UpdateProfileViewModel : BaseViewModel
{
    private readonly IDatabaseService _databaseService;

    private string _username = string.Empty;
    private string _fullName = string.Empty;
    private string _email = string.Empty;
    private string _currentPassword = string.Empty;
    private string _newPassword = string.Empty;
    private string _confirmNewPassword = string.Empty;

    public string Username
    {
        get => _username;
        set
        {
            if (_username != value)
            {
                _username = value;
                OnPropertyChanged();
            }
        }
    }

    public string FullName
    {
        get => _fullName;
        set
        {
            if (_fullName != value)
            {
                _fullName = value;
                OnPropertyChanged();
            }
        }
    }

    public string Email
    {
        get => _email;
        set
        {
            if (_email != value)
            {
                _email = value;
                OnPropertyChanged();
            }
        }
    }

    public string CurrentPassword
    {
        get => _currentPassword;
        set
        {
            if (_currentPassword != value)
            {
                _currentPassword = value;
                OnPropertyChanged();
            }
        }
    }

    public string NewPassword
    {
        get => _newPassword;
        set
        {
            if (_newPassword != value)
            {
                _newPassword = value;
                OnPropertyChanged();
            }
        }
    }

    public string ConfirmNewPassword
    {
        get => _confirmNewPassword;
        set
        {
            if (_confirmNewPassword != value)
            {
                _confirmNewPassword = value;
                OnPropertyChanged();
            }
        }
    }

    public ICommand SaveDetailsCommand { get; }

    public UpdateProfileViewModel(IDatabaseService databaseService)
    {
        _databaseService = databaseService;
        Title = "עדכון פרופיל וסיסמה";

        SaveDetailsCommand = new Command(async () => await OnSaveDetailsAsync());
    }

    public async Task LoadCurrentUserAsync()
    {
        if (!await EnsureAccessAsync(UserRole.Customer))
            return;

        var user = AppSession.CurrentUser;
        if (user == null) return;

        Username = user.Username;
        FullName = user.FullName;
        Email = user.Email;
        CurrentPassword = string.Empty;
        NewPassword = string.Empty;
        ConfirmNewPassword = string.Empty;
    }

    private async Task OnSaveDetailsAsync()
    {
        var user = AppSession.CurrentUser;
        if (user == null)
        {
            await ShowAlertAsync("שגיאה", "יש להתחבר תחילה למערכת.", "אישור");
            return;
        }

        string cleanUsername = Username.Trim();
        if (cleanUsername.Length < 2)
        {
            await ShowAlertAsync("שגיאה", "שם המשתמש חייב להכיל לפחות 2 תווים.", "אישור");
            return;
        }

        // אם שם המשתמש שונה - בודקים שהוא אינו תפוס ע"י משתמש אחר
        if (!cleanUsername.Equals(user.Username, StringComparison.OrdinalIgnoreCase))
        {
            bool exists = await _databaseService.DoesUserExistAsync(cleanUsername);
            if (exists)
            {
                await ShowAlertAsync("שגיאה", "שם המשתמש החדש כבר תפוס במערכת.", "אישור");
                return;
            }
        }

        // אם הוזנה סיסמה חדשה - בודקים את הסיסמה הנוכחית והתאמת סיסמאות
        if (!string.IsNullOrEmpty(NewPassword) || !string.IsNullOrEmpty(ConfirmNewPassword))
        {
            if (CurrentPassword != user.Password)
            {
                await ShowAlertAsync("שגיאה", "הסיסמה הנוכחית שהוזנה אינה נכונה.", "אישור");
                return;
            }

            if (NewPassword.Length < 3)
            {
                await ShowAlertAsync("שגיאה", "הסיסמה החדשה חייבת להכיל לפחות 3 תווים.", "אישור");
                return;
            }

            if (NewPassword != ConfirmNewPassword)
            {
                await ShowAlertAsync("שגיאה", "הסיסמה החדשה ואימות הסיסמה אינם תואמים.", "אישור");
                return;
            }

            user.Password = NewPassword;
        }

        user.Username = cleanUsername;
        user.FullName = string.IsNullOrWhiteSpace(FullName) ? cleanUsername : FullName.Trim();
        user.Email = Email.Trim();

        IsLoading = true;
        await _databaseService.UpdateUserAsync(user);
        AppSession.CurrentUser = user;
        IsLoading = false;

        CurrentPassword = string.Empty;
        NewPassword = string.Empty;
        ConfirmNewPassword = string.Empty;

        await ShowAlertAsync("הצלחה", "פרטי הפרופיל עודכנו בהצלחה!", "אישור");
    }
}
