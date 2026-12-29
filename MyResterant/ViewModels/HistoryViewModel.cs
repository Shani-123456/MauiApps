using System.Collections.ObjectModel;
using System.Windows.Input;
using Models;
using Services;

namespace ViewModels;

/// <summary>
/// ViewModel למסך ההיסטוריה (HistoryPage):
/// מציג את היסטוריית החיפושים של המשתמש המחובר ומאפשר להפעיל שוב חיפוש או למחוק פריט
/// </summary>
public class HistoryViewModel : BaseViewModel
{
    private readonly IDatabaseService _databaseService;
    private bool _hasNoHistory;

    public ObservableCollection<SearchHistory> HistoryItems { get; } = new ObservableCollection<SearchHistory>();

    public bool HasNoHistory
    {
        get => _hasNoHistory;
        set
        {
            if (_hasNoHistory != value)
            {
                _hasNoHistory = value;
                OnPropertyChanged();
            }
        }
    }

    public ICommand ReRunSearchCommand { get; }
    public ICommand DeleteHistoryCommand { get; }

    public HistoryViewModel(IDatabaseService databaseService)
    {
        _databaseService = databaseService;
        Title = "היסטוריית חיפושים";

        ReRunSearchCommand = new Command<SearchHistory>(async (item) => await OnReRunSearchAsync(item));
        DeleteHistoryCommand = new Command<SearchHistory>(async (item) => await OnDeleteHistoryAsync(item));
    }

    public async Task LoadHistoryAsync()
    {
        if (!await EnsureAccessAsync(UserRole.Customer))
            return;

        if (AppSession.CurrentUser == null)
        {
            HistoryItems.Clear();
            HasNoHistory = true;
            return;
        }

        IsLoading = true;
        var items = await _databaseService.GetSearchHistoryByUserAsync(AppSession.CurrentUser.Id);

        HistoryItems.Clear();
        foreach (var item in items)
        {
            HistoryItems.Add(item);
        }

        HasNoHistory = HistoryItems.Count == 0;
        IsLoading = false;
    }

    private async Task OnReRunSearchAsync(SearchHistory? item)
    {
        if (item == null) return;

        AppSession.CurrentPreferences = new RestaurantFilterCriteria
        {
            SelectedLocation = item.SelectedLocation,
            UseFoodPreference = item.UseFoodPreference,
            MinFoodRating = item.MinFoodRating,
            UseServicePreference = item.UseServicePreference,
            MinServiceRating = item.MinServiceRating,
            UsePricePreference = item.UsePricePreference,
            MinPriceRating = item.MinPriceRating
        };

        await Shell.Current.GoToAsync("//ResultsPage");
    }

    private async Task OnDeleteHistoryAsync(SearchHistory? item)
    {
        if (item == null) return;

        bool confirm = await ShowConfirmAsync("מחיקת חיפוש", "האם למחוק פריט זה מההיסטוריה?", "מחק", "ביטול");
        if (!confirm) return;

        await _databaseService.DeleteSearchHistoryAsync(item);
        await LoadHistoryAsync();
    }
}
