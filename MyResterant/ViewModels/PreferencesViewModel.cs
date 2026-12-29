using System.Collections.ObjectModel;
using System.Windows.Input;
using Models;
using Services;

namespace ViewModels;

/// <summary>
/// ViewModel למסך בחירת מיקום והעדפות (Preferences):
/// המשתמש יכול לבחור מיקום, ולבחור 0, 1, 2 או את כל 3 הקטגוריות (אוכל, שירות, מחיר 1-10)
/// </summary>
public class PreferencesViewModel : BaseViewModel
{
    private readonly IDatabaseService _databaseService;

    private string _selectedLocation = "הכל";
    private bool _useFoodPreference;
    private int _minFoodRating = 6;
    private bool _useServicePreference;
    private int _minServiceRating = 5;
    private bool _usePricePreference;
    private int _minPriceRating = 6;

    public ObservableCollection<string> Locations { get; } = new ObservableCollection<string>();

    public string SelectedLocation
    {
        get => _selectedLocation;
        set
        {
            if (_selectedLocation != value)
            {
                _selectedLocation = value;
                OnPropertyChanged();
            }
        }
    }

    public bool UseFoodPreference
    {
        get => _useFoodPreference;
        set
        {
            if (_useFoodPreference != value)
            {
                _useFoodPreference = value;
                OnPropertyChanged();
            }
        }
    }

    public int MinFoodRating
    {
        get => _minFoodRating;
        set
        {
            int clamped = Math.Clamp(value, 1, 10);
            if (_minFoodRating != clamped)
            {
                _minFoodRating = clamped;
                OnPropertyChanged();
            }
        }
    }

    public bool UseServicePreference
    {
        get => _useServicePreference;
        set
        {
            if (_useServicePreference != value)
            {
                _useServicePreference = value;
                OnPropertyChanged();
            }
        }
    }

    public int MinServiceRating
    {
        get => _minServiceRating;
        set
        {
            int clamped = Math.Clamp(value, 1, 10);
            if (_minServiceRating != clamped)
            {
                _minServiceRating = clamped;
                OnPropertyChanged();
            }
        }
    }

    public bool UsePricePreference
    {
        get => _usePricePreference;
        set
        {
            if (_usePricePreference != value)
            {
                _usePricePreference = value;
                OnPropertyChanged();
            }
        }
    }

    public int MinPriceRating
    {
        get => _minPriceRating;
        set
        {
            int clamped = Math.Clamp(value, 1, 10);
            if (_minPriceRating != clamped)
            {
                _minPriceRating = clamped;
                OnPropertyChanged();
            }
        }
    }

    public ICommand FindTopRestaurantsCommand { get; }
    public ICommand ShowAllBestCommand { get; }

    public PreferencesViewModel(IDatabaseService databaseService)
    {
        _databaseService = databaseService;
        Title = "בחירת העדפות למסעדה";

        FindTopRestaurantsCommand = new Command(async () => await OnFindTopRestaurantsAsync());
        ShowAllBestCommand = new Command(async () => await OnShowAllBestAsync());
    }

    public async Task LoadLocationsAsync()
    {
        if (!await EnsureAccessAsync(UserRole.Customer))
            return;

        IsLoading = true;
        var cities = await _databaseService.GetDistinctLocationsAsync();
        Locations.Clear();
        foreach (var city in cities)
        {
            Locations.Add(city);
        }

        // שחזור ההעדפות הקודמות שנשמרו בסשן
        var saved = AppSession.CurrentPreferences;
        SelectedLocation = Locations.Contains(saved.SelectedLocation) ? saved.SelectedLocation : "הכל";
        UseFoodPreference = saved.UseFoodPreference;
        MinFoodRating = saved.MinFoodRating;
        UseServicePreference = saved.UseServicePreference;
        MinServiceRating = saved.MinServiceRating;
        UsePricePreference = saved.UsePricePreference;
        MinPriceRating = saved.MinPriceRating;

        IsLoading = false;
    }

    private async Task OnFindTopRestaurantsAsync()
    {
        var criteria = new RestaurantFilterCriteria
        {
            SelectedLocation = string.IsNullOrWhiteSpace(SelectedLocation) ? "הכל" : SelectedLocation,
            UseFoodPreference = UseFoodPreference,
            MinFoodRating = MinFoodRating,
            UseServicePreference = UseServicePreference,
            MinServiceRating = MinServiceRating,
            UsePricePreference = UsePricePreference,
            MinPriceRating = MinPriceRating
        };

        AppSession.CurrentPreferences = criteria;

        // שמירת החיפוש בהיסטוריית החיפושים של המשתמש המחובר
        if (AppSession.CurrentUser != null)
        {
            var previewResults = await _databaseService.GetTopRecommendedRestaurantsAsync(criteria, 10);
            await _databaseService.SaveSearchHistoryAsync(new SearchHistory
            {
                UserId = AppSession.CurrentUser.Id,
                SelectedLocation = criteria.SelectedLocation,
                UseFoodPreference = criteria.UseFoodPreference,
                MinFoodRating = criteria.MinFoodRating,
                UseServicePreference = criteria.UseServicePreference,
                MinServiceRating = criteria.MinServiceRating,
                UsePricePreference = criteria.UsePricePreference,
                MinPriceRating = criteria.MinPriceRating,
                ResultsCount = previewResults.Count,
                SearchedAt = DateTime.Now
            });
        }

        await Shell.Current.GoToAsync("//ResultsPage");
    }

    private async Task OnShowAllBestAsync()
    {
        var criteria = new RestaurantFilterCriteria
        {
            SelectedLocation = "הכל",
            UseFoodPreference = false,
            UseServicePreference = false,
            UsePricePreference = false
        };

        AppSession.CurrentPreferences = criteria;

        if (AppSession.CurrentUser != null)
        {
            var previewResults = await _databaseService.GetTopRecommendedRestaurantsAsync(criteria, 10);
            await _databaseService.SaveSearchHistoryAsync(new SearchHistory
            {
                UserId = AppSession.CurrentUser.Id,
                SelectedLocation = "הכל",
                ResultsCount = previewResults.Count,
                SearchedAt = DateTime.Now
            });
        }

        await Shell.Current.GoToAsync("//ResultsPage");
    }
}
