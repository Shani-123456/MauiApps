using System.Collections.ObjectModel;
using System.Windows.Input;
using Models;
using Services;

namespace ViewModels;

/// <summary>
/// ViewModel למסך ניהול המערכת (AdminPage):
/// זמין למנהל בלבד (UserRole.Admin) - צפייה וניהול אוסף משתמשים עם ObservableCollection<UserItemViewModel>,
/// הוספת משתמש חדש, הוספה והסרה של הרשאות מנהל, חסימה/שחרור, מחיקת משתמשים ומחיקת מסעדות
/// </summary>
public class AdminViewModel : BaseViewModel
{
    private readonly IDatabaseService _databaseService;

    private bool _hasAdminAccess;
    private string _newUsername = string.Empty;
    private string _newPassword = string.Empty;
    private string _newFullName = string.Empty;
    private string _newEmail = string.Empty;
    private bool _newUserIsAdmin;

    public bool HasAdminAccess
    {
        get => _hasAdminAccess;
        set
        {
            if (_hasAdminAccess != value)
            {
                _hasAdminAccess = value;
                OnPropertyChanged();
            }
        }
    }

    // שדות טופס הוספת משתמש חדש ע"י מנהל
    public string NewUsername
    {
        get => _newUsername;
        set
        {
            if (_newUsername != value)
            {
                _newUsername = value;
                OnPropertyChanged();
                ((Command)AddUserCommand).ChangeCanExecute();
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
                ((Command)AddUserCommand).ChangeCanExecute();
            }
        }
    }

    public string NewFullName
    {
        get => _newFullName;
        set
        {
            if (_newFullName != value)
            {
                _newFullName = value;
                OnPropertyChanged();
            }
        }
    }

    public string NewEmail
    {
        get => _newEmail;
        set
        {
            if (_newEmail != value)
            {
                _newEmail = value;
                OnPropertyChanged();
            }
        }
    }

    public bool NewUserIsAdmin
    {
        get => _newUserIsAdmin;
        set
        {
            if (_newUserIsAdmin != value)
            {
                _newUserIsAdmin = value;
                OnPropertyChanged();
            }
        }
    }

    // אוספים דינאמיים להצגה ב-CollectionView
    public ObservableCollection<UserItemViewModel> Users { get; } = new();
    public ObservableCollection<Restaurant> Restaurants { get; } = new();

    // סטטיסטיקות מהירות למנהל
    public int TotalUsersCount => Users.Count;
    public int AdminsCount => Users.Count(u => u.IsAdminRole);
    public int BlockedCount => Users.Count(u => u.IsBlocked);

    public ICommand AddUserCommand { get; }
    public ICommand DeleteRestaurantCommand { get; }
    public ICommand RefreshCommand { get; }

    public AdminViewModel(IDatabaseService databaseService)
    {
        _databaseService = databaseService;
        Title = "ניהול מערכת (Admin)";

        AddUserCommand = new Command(async () => await OnAddUserAsync(), CanAddUser);
        DeleteRestaurantCommand = new Command<Restaurant>(async (rest) => await OnDeleteRestaurantAsync(rest));
        RefreshCommand = new Command(async () => await LoadAdminDataAsync());
    }

    private bool CanAddUser()
    {
        return !IsLoading &&
               !string.IsNullOrWhiteSpace(NewUsername) &&
               !string.IsNullOrWhiteSpace(NewPassword);
    }

    public async Task LoadAdminDataAsync()
    {
        HasAdminAccess = AppSession.HasPermission(UserRole.Admin);
        if (!await EnsureAccessAsync(UserRole.Admin))
        {
            Users.Clear();
            Restaurants.Clear();
            RefreshCounters();
            return;
        }

        IsLoading = true;

        try
        {
            var usersList = await _databaseService.GetAllUsersAsync();
            Users.Clear();
            foreach (var u in usersList)
            {
                Users.Add(CreateUserItem(u));
            }

            var restaurantsList = await _databaseService.GetAllRestaurantsAsync();
            Restaurants.Clear();
            foreach (var r in restaurantsList)
            {
                Restaurants.Add(r);
            }

            RefreshCounters();
        }
        catch (UnauthorizedAccessException ex)
        {
            await ShowAlertAsync("גישה נדחתה", ex.Message, "אישור");
        }
        finally
        {
            IsLoading = false;
        }
    }

    private UserItemViewModel CreateUserItem(User user)
    {
        return new UserItemViewModel(
            user,
            onToggleRole: OnToggleRoleAsync,
            onToggleBlock: OnToggleBlockAsync,
            onDelete: OnDeleteUserAsync);
    }

    private async Task OnAddUserAsync()
    {
        if (!await EnsureAccessAsync(UserRole.Admin)) return;

        if (NewUsername.Trim().Length < 2 || NewPassword.Length < 3)
        {
            await ShowAlertAsync("שגיאת קלט", "שם המשתמש חייב להכיל לפחות 2 תווים והסיסמה לפחות 3 תווים.", "אישור");
            return;
        }

        IsLoading = true;
        ((Command)AddUserCommand).ChangeCanExecute();

        try
        {
            var newUser = new User
            {
                Username = NewUsername.Trim(),
                Password = NewPassword,
                FullName = string.IsNullOrWhiteSpace(NewFullName) ? NewUsername.Trim() : NewFullName.Trim(),
                Email = NewEmail.Trim(),
                Role = NewUserIsAdmin ? "Admin" : "Customer",
                IsBlocked = false
            };

            bool created = await _databaseService.AddUserByAdminAsync(newUser);
            if (created)
            {
                // הוספה דינאמית לאוסף ה-ObservableCollection כדי שהמסך יתעדכן מיידית
                Users.Add(CreateUserItem(newUser));
                RefreshCounters();

                NewUsername = string.Empty;
                NewPassword = string.Empty;
                NewFullName = string.Empty;
                NewEmail = string.Empty;
                NewUserIsAdmin = false;

                await ShowAlertAsync("הצלחה", $"המשתמש \"{newUser.Username}\" נוסף בהצלחה!", "אישור");
            }
            else
            {
                await ShowAlertAsync("שגיאה", "שם המשתמש כבר קיים במערכת.", "אישור");
            }
        }
        catch (UnauthorizedAccessException ex)
        {
            await ShowAlertAsync("גישה נדחתה", ex.Message, "אישור");
        }
        finally
        {
            IsLoading = false;
            ((Command)AddUserCommand).ChangeCanExecute();
        }
    }

    private async Task OnToggleRoleAsync(UserItemViewModel item)
    {
        if (!await EnsureAccessAsync(UserRole.Admin)) return;

        string newRole = item.IsAdminRole ? "Customer" : "Admin";

        try
        {
            await _databaseService.UpdateUserRoleAsync(item.Id, newRole);
            item.Model.Role = newRole;
            item.RefreshDisplay();
            RefreshCounters();
        }
        catch (Exception ex)
        {
            await ShowAlertAsync("פעולה נכשלה", ex.Message, "אישור");
        }
    }

    private async Task OnToggleBlockAsync(UserItemViewModel item)
    {
        if (!await EnsureAccessAsync(UserRole.Admin)) return;

        bool newBlockedState = !item.IsBlocked;

        try
        {
            await _databaseService.SetUserBlockedAsync(item.Id, newBlockedState);
            item.Model.IsBlocked = newBlockedState;
            item.RefreshDisplay();
            RefreshCounters();
        }
        catch (Exception ex)
        {
            await ShowAlertAsync("פעולה נכשלה", ex.Message, "אישור");
        }
    }

    private async Task OnDeleteUserAsync(UserItemViewModel item)
    {
        if (!await EnsureAccessAsync(UserRole.Admin)) return;

        bool confirm = await ShowConfirmAsync("אישור מחיקה", $"האם למחוק את המשתמש \"{item.Username}\"?", "מחק", "ביטול");
        if (!confirm) return;

        try
        {
            await _databaseService.DeleteUserAsync(item.Model);
            Users.Remove(item);
            RefreshCounters();
        }
        catch (Exception ex)
        {
            await ShowAlertAsync("פעולה נכשלה", ex.Message, "אישור");
        }
    }

    private async Task OnDeleteRestaurantAsync(Restaurant? restaurant)
    {
        if (restaurant == null || !await EnsureAccessAsync(UserRole.Admin)) return;

        bool confirm = await ShowConfirmAsync("אישור מחיקה", $"האם למחוק את המסעדה \"{restaurant.Name}\" ואת כל דירוגיה?", "מחק", "ביטול");
        if (!confirm) return;

        try
        {
            await _databaseService.DeleteRestaurantAsync(restaurant);
            Restaurants.Remove(restaurant);
        }
        catch (Exception ex)
        {
            await ShowAlertAsync("פעולה נכשלה", ex.Message, "אישור");
        }
    }

    private void RefreshCounters()
    {
        OnPropertyChanged(nameof(TotalUsersCount));
        OnPropertyChanged(nameof(AdminsCount));
        OnPropertyChanged(nameof(BlockedCount));
    }
}
