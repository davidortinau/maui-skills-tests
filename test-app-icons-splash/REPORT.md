# App Icons & Splash Screen Configuration Test Report

## Test Prompt
"Set up my app icon and splash screen"

## Test Status: ✅ PASSED

Build succeeded with properly configured app icon and splash screen.

---

## Configuration Overview

### Current Project Configuration (csproj)

The project has the following icon and splash configuration in `TestAppIconsSplash.csproj`:

```xml
<!-- App Icon - Composed/Layered Icon -->
<MauiIcon Include="Resources\AppIcon\appicon.svg" 
          ForegroundFile="Resources\AppIcon\appiconfg.svg" 
          Color="#512BD4" />

<!-- Splash Screen -->
<MauiSplashScreen Include="Resources\Splash\splash.svg" 
                  Color="#512BD4" 
                  BaseSize="128,128" />
```

### Source Assets

| Asset | Path | Purpose |
|-------|------|---------|
| `appicon.svg` | `Resources/AppIcon/appicon.svg` | Background layer of app icon |
| `appiconfg.svg` | `Resources/AppIcon/appiconfg.svg` | Foreground layer (logo/symbol) |
| `splash.svg` | `Resources/Splash/splash.svg` | Splash screen image |

---

## Understanding the Configuration

### App Icon Properties

| Property | Value | Description |
|----------|-------|-------------|
| `Include` | appicon.svg | Background image (required) |
| `ForegroundFile` | appiconfg.svg | Overlay image for composed icons |
| `Color` | #512BD4 | Background fill color (.NET Purple) |
| `ForegroundScale` | Not set (default) | Scale of foreground layer (0.0-1.0) |
| `BaseSize` | Not set (default: 456,456) | Logical size before platform scaling |
| `TintColor` | Not set | Optional recoloring of icon |

### Splash Screen Properties

| Property | Value | Description |
|----------|-------|-------------|
| `Include` | splash.svg | Splash image source |
| `Color` | #512BD4 | Background color |
| `BaseSize` | 128,128 | Logical size of splash image |
| `TintColor` | Not set | Optional recoloring |

---

## How to Customize

### Basic Single-Layer Icon

```xml
<MauiIcon Include="Resources\AppIcon\myicon.svg"
          Color="#FF5733" />
```

### Composed Icon with Scaling

```xml
<MauiIcon Include="Resources\AppIcon\appicon.svg"
          ForegroundFile="Resources\AppIcon\appiconfg.svg"
          ForegroundScale="0.65"
          Color="#512BD4" />
```
- `ForegroundScale="0.65"` keeps the logo inside Android adaptive icon safe zones

### Tinted Icon (Single Color)

```xml
<MauiIcon Include="Resources\AppIcon\icon.svg"
          Color="#FFFFFF"
          TintColor="#512BD4" />
```

### Custom Splash Screen

```xml
<MauiSplashScreen Include="Resources\Splash\splash.svg"
                  Color="#1E90FF"
                  BaseSize="200,200"
                  TintColor="#FFFFFF" />
```

### Using PNG Instead of SVG

```xml
<MauiIcon Include="Resources\AppIcon\icon.png" Resize="false" />
<MauiSplashScreen Include="Resources\Splash\splash.png" 
                  Color="#512BD4" 
                  Resize="false" />
```

---

## Build Output

### Generated Assets for Mac Catalyst

| Generated File | Purpose |
|----------------|---------|
| `appicon.icns` | Mac app icon bundle |
| `Assets.car` | Compiled asset catalog (contains icon variants) |

### Platform-Specific References

| Platform | Icon Reference | Splash Reference |
|----------|----------------|------------------|
| **Mac Catalyst** | `Info.plist` → `CFBundleIconFile = "appicon"` | Auto-generated storyboard |
| **iOS** | `Info.plist` → `XSAppIconAssets` | `UILaunchStoryboardName` |
| **Android** | `AndroidManifest.xml` → `@mipmap/appicon` | `Maui.SplashTheme` |
| **Windows** | Auto-configured | Auto-configured |

---

## Best Practices

1. **Use SVG sources** - Single file, infinite scaling, smaller repo
2. **Use composed icons** - `ForegroundFile` + `ForegroundScale="0.65"` for Android adaptive icons
3. **Keep splash simple** - Complex SVGs slow builds and may render incorrectly
4. **Avoid transparent backgrounds** - Some platforms show black instead of alpha
5. **Test on real devices** - Emulators may mask icon cropping issues

---

## Troubleshooting Quick Reference

| Issue | Solution |
|-------|----------|
| Icon appears blank | Check `Color` vs `TintColor`; verify SVG has paths |
| Default .NET logo shows | Verify `MauiSplashScreen` in `.csproj` |
| Android icon clipped | Use `ForegroundScale="0.65"` |
| SVG build error | Simplify SVG or use PNG with `Resize="false"` |
| Wrong icon size | Set explicit `BaseSize` property |

---

## Build Verification

```
Build succeeded in 8.3s
Output: bin/Debug/net10.0-maccatalyst/maccatalyst-arm64/TestAppIconsSplash.app
```

The `Microsoft.Maui.Resizetizer` MSBuild task successfully:
- Converted SVG sources to platform-specific PNG/ICNS formats
- Generated proper icon sizes for all densities
- Created the splash screen assets
