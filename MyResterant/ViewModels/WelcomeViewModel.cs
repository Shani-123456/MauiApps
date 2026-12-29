using System.Windows.Input;

namespace ViewModels;

/// <summary>
/// ViewModel למסך הפתיחה (Welcome) המוביל למסך הבית עם שלושת האפשרויות
/// </summary>
public class WelcomeViewModel : BaseViewModel
{
    public ICommand EnterHomeCommand { get; }

    public WelcomeViewModel()
    {
        EnterHomeCommand = new Command(async () => await Shell.Current.GoToAsync("//HomePage"));
    }
}
