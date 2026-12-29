using System.Windows.Input;
using Models;
using Services;

namespace ViewModels;

/// <summary>
/// ViewModel למסך הוספת דירוג מסעדה (AddRatingPage):
/// קולט שם מסעדה, מיקום ודירוגי אוכל/שירות/מחיר (1 עד 10), שומר ב-SQLite וחוזר למסך הבית
/// </summary>
public class AddRatingViewModel : BaseViewModel
{
    private readonly IDatabaseService _databaseService;

    private string _restaurantName = string.Empty;
    private string _location = string.Empty;
    private int _foodScore = 7;
    private int _serviceScore = 7;
    private int _priceScore = 7;
    private string _errorMessage = string.Empty;

    public string RestaurantName
    {
        get => _restaurantName;
        set
        {
            if (_restaurantName != value)
            {
                _restaurantName = value;
                OnPropertyChanged();
                ((Command)SubmitRatingCommand).ChangeCanExecute();
            }
        }
    }

    public string Location
    {
        get => _location;
        set
        {
            if (_location != value)
            {
                _location = value;
                OnPropertyChanged();
                ((Command)SubmitRatingCommand).ChangeCanExecute();
            }
        }
    }

    public int FoodScore
    {
        get => _foodScore;
        set
        {
            int clamped = Math.Clamp(value, 1, 10);
            if (_foodScore != clamped)
            {
                _foodScore = clamped;
                OnPropertyChanged();
            }
        }
    }

    public int ServiceScore
    {
        get => _serviceScore;
        set
        {
            int clamped = Math.Clamp(value, 1, 10);
            if (_serviceScore != clamped)
            {
                _serviceScore = clamped;
                OnPropertyChanged();
            }
        }
    }

    public int PriceScore
    {
        get => _priceScore;
        set
        {
            int clamped = Math.Clamp(value, 1, 10);
            if (_priceScore != clamped)
            {
                _priceScore = clamped;
                OnPropertyChanged();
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

    public ICommand SubmitRatingCommand { get; }
    public ICommand BackToHomeCommand { get; }

    public AddRatingViewModel(IDatabaseService databaseService)
    {
        _databaseService = databaseService;
        Title = "הוספת דירוג מסעדה";

        SubmitRatingCommand = new Command(async () => await OnSubmitAsync(), CanSubmit);
        BackToHomeCommand = new Command(async () => await Shell.Current.GoToAsync("//HomePage"));
    }

    private bool CanSubmit()
    {
        return !IsLoading &&
               !string.IsNullOrWhiteSpace(RestaurantName) &&
               !string.IsNullOrWhiteSpace(Location);
    }

    private async Task OnSubmitAsync()
    {
        if (IsLoading) return;
        ErrorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(RestaurantName) || string.IsNullOrWhiteSpace(Location))
        {
            ErrorMessage = "יש להזין שם מסעדה ומיקום.";
            return;
        }

        IsLoading = true;
        ((Command)SubmitRatingCommand).ChangeCanExecute();

        int currentUserId = AppSession.CurrentUser?.Id ?? 0;

        await _databaseService.AddRestaurantRatingAsync(
            RestaurantName.Trim(),
            Location.Trim(),
            FoodScore,
            ServiceScore,
            PriceScore,
            currentUserId);

        IsLoading = false;
        ((Command)SubmitRatingCommand).ChangeCanExecute();

        await ShowAlertAsync("הדירוג נשמר", $"הדירוג עבור \"{RestaurantName.Trim()}\" נשמר בהצלחה במסד הנתונים!", "אישור");

        RestaurantName = string.Empty;
        Location = string.Empty;
        FoodScore = 7;
        ServiceScore = 7;
        PriceScore = 7;

        await Shell.Current.GoToAsync("//HomePage");
    }
}
