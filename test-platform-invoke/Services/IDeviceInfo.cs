namespace TestPlatformInvoke.Services;

/// <summary>
/// Interface for retrieving platform-specific device information.
/// </summary>
public interface IPlatformDeviceInfo
{
    /// <summary>
    /// Gets the device name.
    /// </summary>
    string GetDeviceName();

    /// <summary>
    /// Gets the operating system version.
    /// </summary>
    string GetOsVersion();

    /// <summary>
    /// Gets the platform name (e.g., "Mac Catalyst", "iOS").
    /// </summary>
    string GetPlatformName();
}
