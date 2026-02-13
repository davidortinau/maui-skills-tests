using TestDependencyInjection.Services;

namespace TestDependencyInjection;

public partial class MainPage : ContentPage
{
	private readonly IDataService _dataService;
	int count = 0;

	// Constructor injection - DI container resolves IDataService automatically
	public MainPage(IDataService dataService)
	{
		_dataService = dataService;
		InitializeComponent();
		LoadDataFromService();
	}

	private void LoadDataFromService()
	{
		// Display data from the injected service
		ServiceMessageLabel.Text = _dataService.GetWelcomeMessage();
	}

	private void OnCounterClicked(object? sender, EventArgs e)
	{
		count++;

		if (count == 1)
			CounterBtn.Text = $"Clicked {count} time";
		else
			CounterBtn.Text = $"Clicked {count} times";

		SemanticScreenReader.Announce(CounterBtn.Text);
	}
}
