namespace TestGeolocation;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
	}

	private async void OnGetLocationClicked(object? sender, EventArgs e)
	{
		GetLocationBtn.IsEnabled = false;
		LoadingIndicator.IsRunning = true;
		LoadingIndicator.IsVisible = true;
		ErrorLabel.IsVisible = false;
		StatusLabel.Text = "Checking permissions...";

		try
		{
			// Request permission first
			var status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
			
			if (status != PermissionStatus.Granted)
			{
				ShowError($"Location permission denied: {status}");
				StatusLabel.Text = "Permission not granted";
				return;
			}

			StatusLabel.Text = "Getting location...";

			// Get current location with timeout
			var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
			using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(15));
			var location = await Geolocation.Default.GetLocationAsync(request, cts.Token);

			if (location is null)
			{
				ShowError("Could not get location. GPS may be off or unavailable.");
				StatusLabel.Text = "Location unavailable";
				return;
			}

			// Display location data
			LatitudeLabel.Text = $"Latitude: {location.Latitude:F6}°";
			LongitudeLabel.Text = $"Longitude: {location.Longitude:F6}°";
			AccuracyLabel.Text = $"Accuracy: {location.Accuracy:F1} meters";
			TimestampLabel.Text = $"Timestamp: {location.Timestamp:G}";
			
			LocationFrame.IsVisible = true;
			StatusLabel.Text = "Location retrieved successfully";
		}
		catch (FeatureNotSupportedException)
		{
			ShowError("Geolocation is not supported on this device.");
			StatusLabel.Text = "Not supported";
		}
		catch (PermissionException ex)
		{
			ShowError($"Location permission error: {ex.Message}");
			StatusLabel.Text = "Permission error";
		}
		catch (OperationCanceledException)
		{
			ShowError("Location request timed out.");
			StatusLabel.Text = "Timed out";
		}
		catch (Exception ex)
		{
			ShowError($"Error: {ex.Message}");
			StatusLabel.Text = "Error occurred";
		}
		finally
		{
			LoadingIndicator.IsRunning = false;
			LoadingIndicator.IsVisible = false;
			GetLocationBtn.IsEnabled = true;
		}
	}

	private void ShowError(string message)
	{
		ErrorLabel.Text = message;
		ErrorLabel.IsVisible = true;
	}
}
