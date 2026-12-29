using System.Windows.Input;

namespace ViewModels;

/// <summary>
/// ViewModel למסך צור קשר (Contact)
/// </summary>
public class ContactViewModel : BaseViewModel
{
    private string _senderName = string.Empty;
    private string _senderEmail = string.Empty;
    private string _message = string.Empty;

    public string SenderName
    {
        get => _senderName;
        set
        {
            if (_senderName != value)
            {
                _senderName = value;
                OnPropertyChanged();
                ((Command)SendMessageCommand).ChangeCanExecute();
            }
        }
    }

    public string SenderEmail
    {
        get => _senderEmail;
        set
        {
            if (_senderEmail != value)
            {
                _senderEmail = value;
                OnPropertyChanged();
                ((Command)SendMessageCommand).ChangeCanExecute();
            }
        }
    }

    public string Message
    {
        get => _message;
        set
        {
            if (_message != value)
            {
                _message = value;
                OnPropertyChanged();
                ((Command)SendMessageCommand).ChangeCanExecute();
            }
        }
    }

    public ICommand SendMessageCommand { get; }

    public ContactViewModel()
    {
        Title = "צור קשר";
        SendMessageCommand = new Command(async () => await OnSendMessageAsync(), CanSend);
    }

    private bool CanSend()
    {
        return !string.IsNullOrWhiteSpace(SenderName) &&
               !string.IsNullOrWhiteSpace(SenderEmail) &&
               !string.IsNullOrWhiteSpace(Message);
    }

    private async Task OnSendMessageAsync()
    {
        await ShowAlertAsync("הפנייה נשלחה", "תודה על פנייתך! צוות MyRestaurant יחזור אליך בהקדם.", "אישור");

        SenderName = string.Empty;
        SenderEmail = string.Empty;
        Message = string.Empty;
    }
}
