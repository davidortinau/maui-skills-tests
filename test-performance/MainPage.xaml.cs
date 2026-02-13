using TestPerformance.ViewModels;

namespace TestPerformance;

public partial class MainPage : ContentPage
{
	private readonly MainViewModel _viewModel;

	public MainPage()
	{
		InitializeComponent();
		
		// Set BindingContext for compiled bindings
		_viewModel = new MainViewModel();
		BindingContext = _viewModel;
	}

	private void OnCounterClicked(object? sender, EventArgs e)
	{
		_viewModel.IncrementCounter();
		SemanticScreenReader.Announce(_viewModel.CounterText);
	}
}
