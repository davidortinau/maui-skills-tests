namespace TestShellNavigation;

public partial class MainPage : ContentPage
{
	int count = 0;

	public MainPage()
	{
		InitializeComponent();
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

	private async void OnNavigateClicked(object? sender, EventArgs e)
	{
		// Navigate to Settings page using registered route with query parameter
		await Shell.Current.GoToAsync($"settingsdetails?message=HelloFromHome");
	}
}
