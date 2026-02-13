using TestUnitTesting.ViewModels;

namespace TestUnitTesting.Tests;

public class CounterViewModelTests
{
    private CounterViewModel CreateSut() => new();

    [Fact]
    public void Counter_DefaultsToZero()
    {
        // Arrange & Act
        var sut = CreateSut();

        // Assert
        Assert.Equal(0, sut.Counter);
    }

    [Fact]
    public void IncrementCommand_IncreasesCounter()
    {
        // Arrange
        var sut = CreateSut();

        // Act
        sut.IncrementCommand.Execute(null);

        // Assert
        Assert.Equal(1, sut.Counter);
    }

    [Fact]
    public void IncrementCommand_MultipleExecutions_IncreasesCounterCorrectly()
    {
        // Arrange
        var sut = CreateSut();

        // Act
        sut.IncrementCommand.Execute(null);
        sut.IncrementCommand.Execute(null);
        sut.IncrementCommand.Execute(null);

        // Assert
        Assert.Equal(3, sut.Counter);
    }

    [Fact]
    public void DecrementCommand_DecreasesCounter()
    {
        // Arrange
        var sut = CreateSut();
        sut.Counter = 5;

        // Act
        sut.DecrementCommand.Execute(null);

        // Assert
        Assert.Equal(4, sut.Counter);
    }

    [Fact]
    public void DecrementCommand_CannotExecute_WhenCounterIsZero()
    {
        // Arrange
        var sut = CreateSut();

        // Assert
        Assert.False(sut.DecrementCommand.CanExecute(null));
    }

    [Fact]
    public void DecrementCommand_CanExecute_WhenCounterIsPositive()
    {
        // Arrange
        var sut = CreateSut();
        sut.Counter = 1;

        // Assert
        Assert.True(sut.DecrementCommand.CanExecute(null));
    }

    [Fact]
    public void ResetCommand_SetsCounterToZero()
    {
        // Arrange
        var sut = CreateSut();
        sut.Counter = 10;

        // Act
        sut.ResetCommand.Execute(null);

        // Assert
        Assert.Equal(0, sut.Counter);
    }

    [Fact]
    public void Counter_RaisesPropertyChanged()
    {
        // Arrange
        var sut = CreateSut();
        var propertyChangedRaised = false;
        sut.PropertyChanged += (sender, args) =>
        {
            if (args.PropertyName == nameof(CounterViewModel.Counter))
                propertyChangedRaised = true;
        };

        // Act
        sut.Counter = 5;

        // Assert
        Assert.True(propertyChangedRaised);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(5, 6)]
    [InlineData(99, 100)]
    public void IncrementCommand_IncrementsFromAnyValue(int initialValue, int expected)
    {
        // Arrange
        var sut = CreateSut();
        sut.Counter = initialValue;

        // Act
        sut.IncrementCommand.Execute(null);

        // Assert
        Assert.Equal(expected, sut.Counter);
    }
}
