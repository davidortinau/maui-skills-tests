namespace TestGestures;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
		SetupCodeBehindGestures();
	}

	/// <summary>
	/// Setup gestures via code-behind (C# approach)
	/// </summary>
	private void SetupCodeBehindGestures()
	{
		// Add TapGestureRecognizer via code
		var tapGesture = new TapGestureRecognizer { NumberOfTapsRequired = 1 };
		tapGesture.Tapped += OnCodeBehindLabelTapped;
		CodeBehindLabel.GestureRecognizers.Add(tapGesture);

		// Add SwipeGestureRecognizer via code for up/down
		var swipeUp = new SwipeGestureRecognizer { Direction = SwipeDirection.Up, Threshold = 100 };
		swipeUp.Swiped += OnSwipeBoxSwiped;
		SwipeBox.GestureRecognizers.Add(swipeUp);

		var swipeDown = new SwipeGestureRecognizer { Direction = SwipeDirection.Down, Threshold = 100 };
		swipeDown.Swiped += OnSwipeBoxSwiped;
		SwipeBox.GestureRecognizers.Add(swipeDown);
	}

	// XAML Gesture Handlers

	private void OnImageTapped(object? sender, TappedEventArgs e)
	{
		UpdateStatus("Single tap detected on image!");
		AnimateElement(TappableImage);
	}

	private void OnImageDoubleTapped(object? sender, TappedEventArgs e)
	{
		UpdateStatus("Double tap detected on image!");
		AnimateElement(TappableImage);
	}

	private async void OnSwipeToDelete(object? sender, SwipedEventArgs e)
	{
		if (sender is Border border)
		{
			UpdateStatus($"Swipe LEFT detected - Item deleted!");
			
			// Animate and hide the item
			await Task.WhenAll(
				border.FadeToAsync(0, 300),
				border.TranslateToAsync(-300, 0, 300)
			);
		}
	}

	private void OnSwipeRight(object? sender, SwipedEventArgs e)
	{
		UpdateStatus($"Swipe RIGHT detected - Action triggered!");
	}

	// Code-behind Gesture Handlers

	private void OnCodeBehindLabelTapped(object? sender, TappedEventArgs e)
	{
		UpdateStatus("Tap detected on code-behind label!");
		AnimateElement(CodeBehindLabel);
	}

	private void OnSwipeBoxSwiped(object? sender, SwipedEventArgs e)
	{
		UpdateStatus($"Swipe {e.Direction} detected on box (code-behind)!");
		
		// Visual feedback
		if (e.Direction == SwipeDirection.Up)
			SwipeBox.Color = Colors.Green;
		else if (e.Direction == SwipeDirection.Down)
			SwipeBox.Color = Colors.Red;
	}

	// Utility Methods

	private void UpdateStatus(string message)
	{
		GestureStatusLabel.Text = message;
		System.Diagnostics.Debug.WriteLine($"[Gesture] {message}");
	}

	private async void AnimateElement(View element)
	{
		await element.ScaleToAsync(0.9, 100);
		await element.ScaleToAsync(1.0, 100);
	}

	private void OnResetClicked(object? sender, EventArgs e)
	{
		// Reset swipe items
		SwipeItem1.Opacity = 1;
		SwipeItem1.TranslationX = 0;
		SwipeItem2.Opacity = 1;
		SwipeItem2.TranslationX = 0;
		SwipeItem3.Opacity = 1;
		SwipeItem3.TranslationX = 0;
		
		// Reset box color
		SwipeBox.Color = Color.FromArgb("#00BCD4");
		
		UpdateStatus("Items reset - Ready for gestures!");
	}
}
