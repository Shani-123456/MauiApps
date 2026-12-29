using Services;
using ViewModels;

namespace Views;

public partial class HistoryPage : ContentPage
{
    public HistoryPage() : this(new HistoryViewModel(new SQLiteDatabaseService()))
    {
    }

    public HistoryPage(HistoryViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is HistoryViewModel viewModel)
        {
            await viewModel.LoadHistoryAsync();
        }
    }
}
