using System.Windows.Input;

namespace TestUnitTesting.ViewModels;

public class CounterViewModel : INotifyPropertyChangedBase
{
    private int _counter;
    private readonly RelayCommand _decrementCommand;

    public CounterViewModel()
    {
        IncrementCommand = new RelayCommand(Increment);
        _decrementCommand = new RelayCommand(Decrement, () => Counter > 0);
        DecrementCommand = _decrementCommand;
        ResetCommand = new RelayCommand(Reset);
    }

    public int Counter
    {
        get => _counter;
        set
        {
            if (_counter != value)
            {
                _counter = value;
                OnPropertyChanged(nameof(Counter));
                _decrementCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public ICommand IncrementCommand { get; }
    public ICommand DecrementCommand { get; }
    public ICommand ResetCommand { get; }

    private void Increment() => Counter++;
    private void Decrement() => Counter--;
    private void Reset() => Counter = 0;
}

public abstract class INotifyPropertyChangedBase : System.ComponentModel.INotifyPropertyChanged
{
    public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(propertyName));
    }
}

/// <summary>
/// Simple relay command for testability without MAUI dependencies
/// </summary>
public class RelayCommand : ICommand
{
    private readonly Action _execute;
    private readonly Func<bool>? _canExecute;

    public RelayCommand(Action execute, Func<bool>? canExecute = null)
    {
        _execute = execute ?? throw new ArgumentNullException(nameof(execute));
        _canExecute = canExecute;
    }

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter) => _canExecute?.Invoke() ?? true;

    public void Execute(object? parameter) => _execute();

    public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}
