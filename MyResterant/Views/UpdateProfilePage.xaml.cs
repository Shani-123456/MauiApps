using Services;
using ViewModels;

namespace Views;

public partial class UpdateProfilePage : ContentPage
{
    public UpdateProfilePage() : this(new UpdateProfileViewModel(new SQLiteDatabaseService()))
    {
    }

    public UpdateProfilePage(UpdateProfileViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is UpdateProfileViewModel viewModel)
        {
            await viewModel.LoadCurrentUserAsync();
        }
    }
}
