using Microsoft.Maui.ApplicationModel;

namespace TestPermissions;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		// Check initial permission statuses
		await RefreshCameraStatus();
		await RefreshLocationStatus();
	}

	// Camera Permission Handlers
	private async void OnCheckCameraClicked(object? sender, EventArgs e)
	{
		await RefreshCameraStatus();
		LogAction("Checked camera permission status");
	}

	private async void OnRequestCameraClicked(object? sender, EventArgs e)
	{
		var status = await CheckAndRequestPermissionAsync<Permissions.Camera>();
		UpdateCameraStatus(status);
		LogAction($"Requested camera permission: {status}");
	}

	// Location Permission Handlers
	private async void OnCheckLocationClicked(object? sender, EventArgs e)
	{
		await RefreshLocationStatus();
		LogAction("Checked location permission status");
	}

	private async void OnRequestLocationClicked(object? sender, EventArgs e)
	{
		var status = await CheckAndRequestPermissionAsync<Permissions.LocationWhenInUse>();
		UpdateLocationStatus(status);
		LogAction($"Requested location permission: {status}");
	}

	// Check-Before-Request Pattern (from skill documentation)
	private async Task<PermissionStatus> CheckAndRequestPermissionAsync<T>() where T : Permissions.BasePermission, new()
	{
		var status = await Permissions.CheckStatusAsync<T>();
		if (status == PermissionStatus.Granted)
			return status;

		if (status == PermissionStatus.Denied && DeviceInfo.Platform == DevicePlatform.iOS)
		{
			// iOS only allows one request; after denial user must go to Settings
			await DisplayAlertAsync("Permission Denied", 
				"This permission was denied. Please go to Settings to enable it.", "OK");
			return status;
		}

		if (Permissions.ShouldShowRationale<T>())
		{
			await DisplayAlertAsync("Permission Needed",
				"This feature requires the requested permission to function properly.", "OK");
		}

		return await Permissions.RequestAsync<T>();
	}

	// Status Update Helpers
	private async Task RefreshCameraStatus()
	{
		var status = await Permissions.CheckStatusAsync<Permissions.Camera>();
		UpdateCameraStatus(status);
	}

	private async Task RefreshLocationStatus()
	{
		var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
		UpdateLocationStatus(status);
	}

	private void UpdateCameraStatus(PermissionStatus status)
	{
		CameraStatusLabel.Text = $"Status: {GetStatusDescription(status)}";
		CameraStatusLabel.TextColor = GetStatusColor(status);
	}

	private void UpdateLocationStatus(PermissionStatus status)
	{
		LocationStatusLabel.Text = $"Status: {GetStatusDescription(status)}";
		LocationStatusLabel.TextColor = GetStatusColor(status);
	}

	// Status Description and Color Helpers
	private static string GetStatusDescription(PermissionStatus status) => status switch
	{
		PermissionStatus.Unknown => "Unknown (not supported on platform)",
		PermissionStatus.Denied => "Denied (user denied permission)",
		PermissionStatus.Disabled => "Disabled (feature disabled on device)",
		PermissionStatus.Granted => "Granted ✓",
		PermissionStatus.Restricted => "Restricted (limited by policy)",
		PermissionStatus.Limited => "Limited (partial access)",
		_ => status.ToString()
	};

	private static Color GetStatusColor(PermissionStatus status) => status switch
	{
		PermissionStatus.Granted => Colors.Green,
		PermissionStatus.Limited => Colors.Orange,
		PermissionStatus.Denied => Colors.Red,
		PermissionStatus.Disabled => Colors.Red,
		PermissionStatus.Restricted => Colors.Orange,
		_ => Colors.Gray
	};

	private void LogAction(string message)
	{
		ActionLogLabel.Text = $"[{DateTime.Now:HH:mm:ss}] {message}";
	}
}
