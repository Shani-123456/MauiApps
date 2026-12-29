using System.Windows.Input;
using Models;
using Services;

namespace ViewModels;

/// <summary>
/// ViewModel למסך ההרשמה (Register):
/// בודק תקינות קלט, מוודא שהמשתמש אינו קיים, שומר ב-SQLite ומחזיר למסך הבית
/// </summary>
public class RegisterViewModel : BaseViewModel
{
    private readonly IDatabaseService _databaseService;

    private string _username = string.Empty;
    private string _fullName = string.Empty;
    private string _email = string.Empty;
    private string _password = string.Empty;
    private string _confirmPassword = string.Empty;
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
                ((Command)RegisterCommand).ChangeCanExecute();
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

    public string Password
    {
        get => _password;
        set
        {
            if (_password != value)
            {
                _password = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsPasswordMatch));
                ((Command)RegisterCommand).ChangeCanExecute();
            }
        }
    }

    public string ConfirmPassword
    {
        get => _confirmPassword;
        set
        {
            if (_confirmPassword != value)
            {
                _confirmPassword = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsPasswordMatch));
                ((Command)RegisterCommand).ChangeCanExecute();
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

    public bool IsPasswordMatch => !string.IsNullOrEmpty(Password) && Password == ConfirmPassword;

    public ICommand RegisterCommand { get; }
    public ICommand BackToHomeCommand { get; }

    public RegisterViewModel(IDatabaseService databaseService)
    {
        _databaseService = databaseService;
        Title = "הרשמה לאתר";

        RegisterCommand = new Command(async () => await OnRegisterAsync(), CanRegister);
        BackToHomeCommand = new Command(async () => await Shell.Current.GoToAsync("//HomePage"));
    }

    private bool CanRegister()
    {
        return !IsLoading &&
               !string.IsNullOrWhiteSpace(Username) &&
               !string.IsNullOrWhiteSpace(Password) &&
               !string.IsNullOrWhiteSpace(ConfirmPassword);
    }

    private async Task OnRegisterAsync()
    {
        if (IsLoading) return;
        ErrorMessage = string.Empty;

        // בדיקות תקינות קלט בסיסיות
        if (Username.Trim().Length < 2)
        {
            ErrorMessage = "שם המשתמש חייב להכיל לפחות 2 תווים.";
            return;
        }

        if (Password.Length < 3)
        {
            ErrorMessage = "הסיסמה חייבת להכיל לפחות 3 תווים.";
            return;
        }

        if (Password != ConfirmPassword)
        {
            ErrorMessage = "הסיסמאות אינן תואמות.";
            return;
        }

        IsLoading = true;
        ((Command)RegisterCommand).ChangeCanExecute();

        // בדיקה מול השירות שהמשתמש אינו קיים כבר במערכת
        bool exists = await _databaseService.DoesUserExistAsync(Username.Trim());
        if (exists)
        {
            IsLoading = false;
            ((Command)RegisterCommand).ChangeCanExecute();
            ErrorMessage = "שם המשתמש כבר קיים במערכת. נסו שם אחר.";
            await ShowAlertAsync("שגיאה בהרשמה", ErrorMessage, "אישור");
            return;
        }

        var newUser = new User
        {
            Username = Username.Trim(),
            FullName = string.IsNullOrWhiteSpace(FullName) ? Username.Trim() : FullName.Trim(),
            Email = Email.Trim(),
            Password = Password,
            Role = "Customer",
            IsBlocked = false
        };

        bool isSuccess = await _databaseService.RegisterUserAsync(newUser);

        IsLoading = false;
        ((Command)RegisterCommand).ChangeCanExecute();

        if (isSuccess)
        {
            await ShowAlertAsync("הרשמה הצליחה", "החשבון נוצר בהצלחה! חוזרים למסך הבית.", "אישור");

            // איפוס שדות וחזרה למסך הבית
            Username = string.Empty;
            FullName = string.Empty;
            Email = string.Empty;
            Password = string.Empty;
            ConfirmPassword = string.Empty;

            await Shell.Current.GoToAsync("//HomePage");
        }
        else
        {
            ErrorMessage = "לא ניתן היה לשמור את המשתמש. נסו שנית.";
            await ShowAlertAsync("שגיאה", ErrorMessage, "אישור");
        }
    }
}
