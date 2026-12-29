using Services;
using ViewModels;

namespace Views;

public partial class ResultsPage : ContentPage
{
    public ResultsPage() : this(new ResultsViewModel(new SQLiteDatabaseService()))
    {
    }

    public ResultsPage(ResultsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is ResultsViewModel viewModel)
        {
            await viewModel.LoadRecommendationsAsync();
        }
    }
}
