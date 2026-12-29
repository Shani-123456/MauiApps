using Services;
using ViewModels;

namespace Views;

public partial class PreferencesPage : ContentPage
{
    public PreferencesPage() : this(new PreferencesViewModel(new SQLiteDatabaseService()))
    {
    }

    public PreferencesPage(PreferencesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is PreferencesViewModel viewModel)
        {
            await viewModel.LoadLocationsAsync();
        }
    }
}
