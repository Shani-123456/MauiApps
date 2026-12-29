using System.Windows.Input;
using Models;

namespace ViewModels;

/// <summary>
/// ViewModel לפריט משתמש בודד בתוך ObservableCollection<UserItemViewModel> במסך הניהול (AdminPage)
/// בדומה לדוגמת TaskItemViewModel ממטלת האסינכרוניות
public class UserItemViewModel : BaseViewModel
{
    private readonly AdminViewModel _adminViewModel;

    public User Model { get; }

    public int Id => Model.Id;
    public string Username => Model.Username;
    public string FullName => Model.FullName;
    public string Email => string.IsNullOrWhiteSpace(Model.Email) ? "לא הוזן אימייל" : Model.Email;

    public bool IsAdminRole => Model.Role == "Admin";
    public bool IsBlocked => Model.IsBlocked;

    public string RoleDisplay => IsAdminRole ? "מנהל מערכת (Admin)" : "משתמש רשום (Customer)";
    public string StatusText => IsBlocked ? "חסום" : "פעיל";

    public string RoleActionText => IsAdminRole ? "הסר הרשאת מנהל" : "הפוך למנהל";
    public string BlockActionText => IsBlocked ? "שחרר חסימה" : "חסום משתמש";

    /// <summary>
    /// מונע מהמנהל המחובר לבטל לעצמו הרשאות, לחסום את עצמו או למחוק את עצמו
    /// </summary>
    public bool IsNotCurrentUser => AppSession.CurrentUser == null || AppSession.CurrentUser.Id != Model.Id;

    public ICommand ToggleRoleCommand { get; }
    public ICommand ToggleBlockCommand { get; }
    public ICommand DeleteCommand { get; }

    public UserItemViewModel(User user, AdminViewModel adminViewModel)
    {
        Model = user;
        _adminViewModel = adminViewModel;

        ToggleRoleCommand = new Command(async () => await _adminViewModel.ToggleRoleAsync(this), () => IsNotCurrentUser);
        ToggleBlockCommand = new Command(async () => await _adminViewModel.ToggleBlockAsync(this), () => IsNotCurrentUser);
        DeleteCommand = new Command(async () => await _adminViewModel.DeleteUserAsync(this), () => IsNotCurrentUser);
    }

    /// <summary>
    /// רענון מאפייני התצוגה לאחר עדכון תפקיד או חסימה
    /// </summary>
    public void RefreshDisplay()
    {
        OnPropertyChanged(nameof(IsAdminRole));
        OnPropertyChanged(nameof(IsBlocked));
        OnPropertyChanged(nameof(RoleDisplay));
        OnPropertyChanged(nameof(StatusText));
        OnPropertyChanged(nameof(RoleActionText));
        OnPropertyChanged(nameof(BlockActionText));
    }
}
