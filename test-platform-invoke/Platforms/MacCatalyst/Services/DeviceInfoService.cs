using UIKit;
using Foundation;

namespace TestPlatformInvoke.Services;

/// <summary>
/// Mac Catalyst implementation of DeviceInfoService.
/// Uses UIKit and Foundation to access device information.
/// </summary>
public partial class DeviceInfoService
{
    public partial string GetDeviceName()
    {
        return UIDevice.CurrentDevice.Name;
    }

    public partial string GetOsVersion()
    {
        var processInfo = new NSProcessInfo();
        var version = processInfo.OperatingSystemVersion;
        return $"{version.Major}.{version.Minor}.{version.PatchVersion}";
    }

    public partial string GetPlatformName()
    {
        return "Mac Catalyst";
    }
}
