using TestPlatformInvoke.Services;

namespace TestPlatformInvoke;

public partial class MainPage : ContentPage
{
	private readonly IPlatformDeviceInfo _deviceInfo;

	public MainPage(IPlatformDeviceInfo deviceInfo)
	{
		InitializeComponent();
		_deviceInfo = deviceInfo;
		
		// Load device info on page load
		LoadDeviceInfo();
	}

	private void LoadDeviceInfo()
	{
		PlatformLabel.Text = _deviceInfo.GetPlatformName();
		DeviceNameLabel.Text = _deviceInfo.GetDeviceName();
		OsVersionLabel.Text = _deviceInfo.GetOsVersion();
	}

	private void OnRefreshClicked(object? sender, EventArgs e)
	{
		LoadDeviceInfo();
		SemanticScreenReader.Announce("Device information refreshed");
	}
}
