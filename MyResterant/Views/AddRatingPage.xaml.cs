using Services;
using ViewModels;

namespace Views;

public partial class AddRatingPage : ContentPage
{
    public AddRatingPage() : this(new AddRatingViewModel(new SQLiteDatabaseService()))
    {
    }

    public AddRatingPage(AddRatingViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
