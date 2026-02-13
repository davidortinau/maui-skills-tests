namespace TestAccessibility;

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

		// Announce status change without moving focus
		SemanticScreenReader.Announce(CounterBtn.Text);
	}

	private void OnInfoClicked(object? sender, EventArgs e)
	{
		StatusLabel.Text = "Help: This app demonstrates accessibility features.";
		// Announce the help message to screen readers
		SemanticScreenReader.Announce(StatusLabel.Text);
	}

	private void OnSubmitClicked(object? sender, EventArgs e)
	{
		var name = NameEntry.Text;
		if (string.IsNullOrWhiteSpace(name))
		{
			StatusLabel.Text = "Error: Please enter your name";
			StatusLabel.TextColor = Colors.Red;
			// Move focus to the error message for accessibility
			StatusLabel.SetSemanticFocus();
		}
		else
		{
			StatusLabel.Text = $"Success: Hello, {name}!";
			StatusLabel.TextColor = Colors.Green;
			// Announce success without moving focus
			SemanticScreenReader.Announce(StatusLabel.Text);
		}
	}
}
