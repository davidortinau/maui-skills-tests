using UIKit;

namespace TestPlatformInvoke.Services;

/// <summary>
/// iOS implementation of DeviceInfoService.
/// Uses UIKit to access device information.
/// </summary>
public partial class DeviceInfoService
{
    public partial string GetDeviceName()
    {
        return UIDevice.CurrentDevice.Name;
    }

    public partial string GetOsVersion()
    {
        return UIDevice.CurrentDevice.SystemVersion;
    }

    public partial string GetPlatformName()
    {
        return "iOS";
    }
}
