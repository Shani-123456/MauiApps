using System.Collections.ObjectModel;
using System.Windows.Input;
using Models;
using Services;

namespace ViewModels;

/// <summary>
/// ViewModel למסך התוצאות הראשי (ResultsPage):
/// מציג עד 10 המסעדות הכי טובות שמתאימות להעדפות שנבחרו
/// </summary>
public class ResultsViewModel : BaseViewModel
{
    private readonly IDatabaseService _databaseService;

    private string _welcomeUserText = string.Empty;
    private string _activeFilterSummary = string.Empty;
    private bool _hasNoResults;

    public ObservableCollection<Restaurant> TopRestaurants { get; } = new ObservableCollection<Restaurant>();

    public string WelcomeUserText
    {
        get => _welcomeUserText;
        set
        {
            if (_welcomeUserText != value)
            {
                _welcomeUserText = value;
                OnPropertyChanged();
            }
        }
    }

    public string ActiveFilterSummary
    {
        get => _activeFilterSummary;
        set
        {
            if (_activeFilterSummary != value)
            {
                _activeFilterSummary = value;
                OnPropertyChanged();
            }
        }
    }

    public bool HasNoResults
    {
        get => _hasNoResults;
        set
        {
            if (_hasNoResults != value)
            {
                _hasNoResults = value;
                OnPropertyChanged();
            }
        }
    }

    public ICommand ChangePreferencesCommand { get; }
    public ICommand ResetFiltersCommand { get; }
    public ICommand AddRatingCommand { get; }

    public ResultsViewModel(IDatabaseService databaseService)
    {
        _databaseService = databaseService;
        Title = "10 המסעדות המומלצות";

        ChangePreferencesCommand = new Command(async () => await Shell.Current.GoToAsync("//PreferencesPage"));
        ResetFiltersCommand = new Command(async () => await OnResetFiltersAsync());
        AddRatingCommand = new Command(async () => await Shell.Current.GoToAsync("AddRatingPage"));
    }

    public async Task LoadRecommendationsAsync()
    {
        if (!await EnsureAccessAsync(UserRole.Customer))
            return;

        IsLoading = true;

        string userName = AppSession.CurrentUser?.Username ?? "אורח";
        WelcomeUserText = $"שלום {userName}, אלו עד 10 המסעדות המתאימות ביותר עבורך:";

        var criteria = AppSession.CurrentPreferences;
        ActiveFilterSummary = BuildSummaryText(criteria);

        var results = await _databaseService.GetTopRecommendedRestaurantsAsync(criteria, topCount: 10);

        TopRestaurants.Clear();
        foreach (var rest in results)
        {
            TopRestaurants.Add(rest);
        }

        HasNoResults = TopRestaurants.Count == 0;
        IsLoading = false;
    }

    private async Task OnResetFiltersAsync()
    {
        AppSession.CurrentPreferences = new RestaurantFilterCriteria();
        await LoadRecommendationsAsync();
    }

    private static string BuildSummaryText(RestaurantFilterCriteria criteria)
    {
        var parts = new List<string>();

        if (!string.IsNullOrWhiteSpace(criteria.SelectedLocation) && criteria.SelectedLocation != "הכל")
            parts.Add($"מיקום: {criteria.SelectedLocation}");

        if (criteria.UseFoodPreference)
            parts.Add($"אוכל: {criteria.MinFoodRating}+");

        if (criteria.UseServicePreference)
            parts.Add($"שירות: {criteria.MinServiceRating}+");

        if (criteria.UsePricePreference)
            parts.Add($"מחיר: {criteria.MinPriceRating}+");

        return parts.Count == 0
            ? "סינון פעיל: ללא העדפות מיוחדות (מדורג מההכי טוב בהכל להכי פחות טוב)"
            : "סינון פעיל: " + string.Join("  |  ", parts);
    }
}
