# Platform Invoke Test Report

## Test: Call a platform-specific API from shared code

### Status: ✅ PASS

### Build Command
```bash
export PATH="$PATH:/usr/local/share/dotnet" && dotnet build -f net10.0-maccatalyst
```

### Build Output
```
Build succeeded in 2.5s
```

---

## Implementation Details

### 1. Interface Definition (`Services/IDeviceInfo.cs`)
Created `IPlatformDeviceInfo` interface (renamed from `IDeviceInfo` to avoid conflict with `Microsoft.Maui.Devices.IDeviceInfo`):

```csharp
public interface IPlatformDeviceInfo
{
    string GetDeviceName();
    string GetOsVersion();
    string GetPlatformName();
}
```

### 2. Partial Class Definition (`Services/DeviceInfoService.cs`)
Cross-platform partial class declaring platform-specific methods:

```csharp
public partial class DeviceInfoService : IPlatformDeviceInfo
{
    public partial string GetDeviceName();
    public partial string GetOsVersion();
    public partial string GetPlatformName();
}
```

### 3. Mac Catalyst Implementation (`Platforms/MacCatalyst/Services/DeviceInfoService.cs`)
Uses `UIKit.UIDevice` and `Foundation.NSProcessInfo` to access native APIs:

```csharp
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
```

### 4. iOS Implementation (`Platforms/iOS/Services/DeviceInfoService.cs`)
Uses `UIKit.UIDevice` to access native APIs:

```csharp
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
```

### 5. Dependency Injection (`MauiProgram.cs`)
Registered the service for constructor injection:

```csharp
builder.Services.AddSingleton<IPlatformDeviceInfo, DeviceInfoService>();
builder.Services.AddTransient<MainPage>();
```

### 6. UI Integration (`MainPage.xaml` + `MainPage.xaml.cs`)
- Displays Platform Name, Device Name, and OS Version
- Uses constructor injection to receive `IPlatformDeviceInfo`
- Provides a Refresh button to reload device info

---

## Key Patterns Demonstrated

| Pattern | Description |
|---------|-------------|
| **Partial Classes** | Split service into cross-platform definition and per-platform implementations |
| **Platform Folder Convention** | `Platforms/{Platform}/Services/` auto-includes files for target platform |
| **Same Namespace** | All partial class files share `TestPlatformInvoke.Services` namespace |
| **Interface + DI** | `IPlatformDeviceInfo` abstraction enables testability and loose coupling |
| **Native API Access** | Direct calls to `UIKit.UIDevice` and `Foundation.NSProcessInfo` |

---

## Files Created/Modified

### Created
- `Services/IDeviceInfo.cs` - Interface definition
- `Services/DeviceInfoService.cs` - Partial class definition
- `Platforms/MacCatalyst/Services/DeviceInfoService.cs` - Mac Catalyst implementation
- `Platforms/iOS/Services/DeviceInfoService.cs` - iOS implementation

### Modified
- `MauiProgram.cs` - DI registration
- `App.xaml.cs` - IServiceProvider injection
- `AppShell.xaml` - Removed DataTemplate
- `AppShell.xaml.cs` - Content resolution from DI
- `MainPage.xaml` - Device info display UI
- `MainPage.xaml.cs` - IPlatformDeviceInfo injection and usage
