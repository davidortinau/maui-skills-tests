namespace TestPlatformInvoke.Services;

/// <summary>
/// Cross-platform service for retrieving device information.
/// Platform-specific implementations are in Platforms/{Platform}/Services/.
/// </summary>
public partial class DeviceInfoService : IPlatformDeviceInfo
{
    public partial string GetDeviceName();
    public partial string GetOsVersion();
    public partial string GetPlatformName();
}
