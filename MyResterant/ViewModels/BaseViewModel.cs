using System.ComponentModel;
using System.Runtime.CompilerServices;
using Models;

namespace ViewModels;

/// <summary>
/// מחלקת בסיס משותפת לכל ה-ViewModels המממשת את INotifyPropertyChanged
/// ומאפשרת עדכון אוטומטי של המסך (Data Binding)
/// </summary>
public abstract class BaseViewModel : INotifyPropertyChanged
{
    private bool _isLoading;
    private string _title = string.Empty;

    public event PropertyChangedEventHandler? PropertyChanged;

    public bool IsLoading
    {
        get => _isLoading;
        set
        {
            if (_isLoading != value)
            {
                _isLoading = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsNotLoading));
            }
        }
    }

    public bool IsNotLoading => !IsLoading;

    public string Title
    {
        get => _title;
        set
        {
            if (_title != value)
            {
                _title = value;
                OnPropertyChanged();
            }
        }
    }

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    #region בקרת גישה למסכים (Screen Access Control)

    /// <summary>
    /// מוודאת שלמשתמש הנוכחי יש את רמת ההרשאה הנדרשת לכניסה למסך.
    /// אם אין הרשאה - מציגה הודעה מתאימה ומחזירה אוטומטית למסך הבית.
    /// </summary>
    protected static async Task<bool> EnsureAccessAsync(UserRole requiredRole)
    {
        if (AppSession.HasPermission(requiredRole))
            return true;

        string message = requiredRole == UserRole.Admin
            ? "אין לך הרשאת גישה למסך זה. המסך מיועד למנהל מערכת (Admin) בלבד."
            : "מסך זה זמין למשתמשים רשומים בלבד. נא להתחבר תחילה.";

        await ShowAlertAsync("גישה נדחתה", message, "אישור");

        if (Shell.Current != null)
        {
            await Shell.Current.GoToAsync("//HomePage");
        }

        return false;
    }

    #endregion

    #region עוזרי הודעות למשתמש (Dialog Helpers)

    protected static async Task ShowAlertAsync(string title, string message, string cancel)
    {
        if (Shell.Current != null)
        {
            await Shell.Current.DisplayAlertAsync(title, message, cancel);
        }
        else if (Application.Current?.Windows.Count > 0 && Application.Current.Windows[0].Page != null)
        {
            await Application.Current.Windows[0].Page!.DisplayAlertAsync(title, message, cancel);
        }
    }

    protected static async Task<bool> ShowConfirmAsync(string title, string message, string accept, string cancel)
    {
        if (Shell.Current != null)
        {
            return await Shell.Current.DisplayAlertAsync(title, message, accept, cancel);
        }

        if (Application.Current?.Windows.Count > 0 && Application.Current.Windows[0].Page != null)
        {
            return await Application.Current.Windows[0].Page!.DisplayAlertAsync(title, message, accept, cancel);
        }

        return false;
    }

    #endregion
}
