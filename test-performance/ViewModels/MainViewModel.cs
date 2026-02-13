using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TestPerformance.ViewModels;

/// <summary>
/// ViewModel demonstrating performance best practices.
/// Use compiled bindings with x:DataType for 8-20x faster binding resolution.
/// </summary>
public class MainViewModel : INotifyPropertyChanged
{
    private int _count;
    private string _counterText = "Click me";

    // Static data - use OneTime binding mode since these never change
    public string WelcomeTitle => "Hello, World!";
    public string WelcomeSubtitle => "Welcome to\n.NET Multi-platform App UI";
    public string BotDescription => "dot net bot in a submarine number ten";

    // Dynamic data - uses default binding mode
    public string CounterText
    {
        get => _counterText;
        set
        {
            if (_counterText != value)
            {
                _counterText = value;
                OnPropertyChanged();
            }
        }
    }

    public void IncrementCounter()
    {
        _count++;
        CounterText = _count == 1 
            ? $"Clicked {_count} time" 
            : $"Clicked {_count} times";
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
