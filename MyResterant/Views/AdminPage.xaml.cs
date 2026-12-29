using Services;
using ViewModels;

namespace Views;

public partial class AdminPage : ContentPage
{
    public AdminPage() : this(new AdminViewModel(new SQLiteDatabaseService()))
    {
    }

    public AdminPage(AdminViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is AdminViewModel viewModel)
        {
            await viewModel.LoadAdminDataAsync();
        }
    }
}
