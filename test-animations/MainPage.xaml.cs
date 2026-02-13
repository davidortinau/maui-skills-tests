namespace TestAnimations;

public partial class MainPage : ContentPage
{
	int count = 0;

	public MainPage()
	{
		InitializeComponent();
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		
		// Fade-in animation when page loads with easing
		// Using FadeToAsync (the newer non-obsolete API)
		await MainContent.FadeToAsync(1, 500, Easing.CubicInOut);
	}

	private async void OnBounceBtnClicked(object? sender, EventArgs e)
	{
		// Bounce animation using ScaleToAsync with various easing
		await BounceBtn.ScaleToAsync(1.3, 100, Easing.CubicOut);
		await BounceBtn.ScaleToAsync(0.9, 100, Easing.CubicIn);
		await BounceBtn.ScaleToAsync(1.1, 100, Easing.CubicOut);
		await BounceBtn.ScaleToAsync(1.0, 100, Easing.SpringOut);
	}

	private async void OnRotatingBorderTapped(object? sender, TappedEventArgs e)
	{
		// Rotation animation with bounce easing
		await RotatingBorder.RotateToAsync(360, 600, Easing.BounceOut);
		RotatingBorder.Rotation = 0; // Reset for next tap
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
