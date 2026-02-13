using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TestDataBinding.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private string _userName = "John Doe";
    private int _counter;
    private string _message = "Welcome!";

    public string UserName
    {
        get => _userName;
        set
        {
            if (_userName != value)
            {
                _userName = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Greeting));
            }
        }
    }

    public int Counter
    {
        get => _counter;
        set
        {
            if (_counter != value)
            {
                _counter = value;
                OnPropertyChanged();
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
            }
        }
    }

    public string Greeting => $"Hello, {UserName}!";

    public Command IncrementCommand { get; }
    public Command UpdateMessageCommand { get; }

    public MainViewModel()
    {
        IncrementCommand = new Command(() => Counter++);
        UpdateMessageCommand = new Command(() => Message = $"Counter is now {Counter}");
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
