using TestUnitTesting.ViewModels;

namespace TestUnitTesting.Tests;

public class CounterViewModelTests
{
    [Fact]
    public void Counter_InitialValue_IsZero()
    {
        var vm = new CounterViewModel();
        Assert.Equal(0, vm.Counter);
    }

    [Fact]
    public void IncrementCommand_IncrementsCounter()
    {
        var vm = new CounterViewModel();
        vm.IncrementCommand.Execute(null);
        Assert.Equal(1, vm.Counter);
    }

    [Fact]
    public void IncrementCommand_MultipleTimes_IncrementsCorrectly()
    {
        var vm = new CounterViewModel();
        vm.IncrementCommand.Execute(null);
        vm.IncrementCommand.Execute(null);
        vm.IncrementCommand.Execute(null);
        Assert.Equal(3, vm.Counter);
    }

    [Fact]
    public void DecrementCommand_CannotExecute_WhenCounterIsZero()
    {
        var vm = new CounterViewModel();
        Assert.False(vm.DecrementCommand.CanExecute(null));
    }

    [Fact]
    public void DecrementCommand_CanExecute_WhenCounterIsPositive()
    {
        var vm = new CounterViewModel();
        vm.IncrementCommand.Execute(null);
        Assert.True(vm.DecrementCommand.CanExecute(null));
    }

    [Fact]
    public void DecrementCommand_DecrementsCounter()
    {
        var vm = new CounterViewModel();
        vm.Counter = 5;
        vm.DecrementCommand.Execute(null);
        Assert.Equal(4, vm.Counter);
    }

    [Fact]
    public void ResetCommand_ResetsCounterToZero()
    {
        var vm = new CounterViewModel();
        vm.Counter = 10;
        vm.ResetCommand.Execute(null);
        Assert.Equal(0, vm.Counter);
    }

    [Fact]
    public void Counter_RaisesPropertyChanged()
    {
        var vm = new CounterViewModel();
        var raised = false;
        vm.PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == nameof(CounterViewModel.Counter))
                raised = true;
        };
        vm.Counter = 5;
        Assert.True(raised);
    }
}
