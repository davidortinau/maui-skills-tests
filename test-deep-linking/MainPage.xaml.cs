namespace TestDeepLinking;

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

	private async void OnTestNavigateClicked(object? sender, EventArgs e)
	{
		// Test navigation to details page with sample parameters
		await Shell.Current.GoToAsync("details?url=testdeeplinking://test&id=sample-123&name=Sample%20Item");
	}
}
