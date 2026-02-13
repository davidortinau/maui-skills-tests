# Hot Reload Diagnostics Test Report

## Test Prompt
> "Hot reload isn't working, help me fix it"

## Skill Used
`maui-hot-reload-diagnostics`

---

## Hot Reload Setup Checklist

### ✅ Prerequisites

| Requirement | Status | Notes |
|------------|--------|-------|
| Debug configuration | Required | Release builds disable hot reload |
| Debugger attached | Required | Start with F5, not Ctrl+F5 |
| File saved | Required | Changes must be saved to disk |
| Code path re-executed | Required for C# | C# changes need re-triggering |

### ✅ XAML Hot Reload Setup

- [x] Project builds in Debug configuration
- [x] Using standard XAML (`.xaml` files)
- [x] No `XamlCompilationOptions.Skip` attribute
- [ ] Linker set to "Don't Link" for iOS (if iOS issues)

### ✅ C# Hot Reload Setup

- [x] UTF-8 with BOM encoding (all `.cs` files should have BOM)
- [x] Method body changes only (adding methods requires restart)
- [x] Re-trigger code path after save

---

## Diagnostic Steps

### Step 1: Verify Environment

```bash
# Check .NET SDK version
dotnet --info

# Check hot reload environment variables
env | grep -iE "(hotreload|editandcontinue|xamarin.*debug)"
```

### Step 2: Enable Diagnostic Logging

```bash
# Mac/Linux - Set before launching IDE
export Microsoft_CodeAnalysis_EditAndContinue_LogDir=/tmp/HotReloadLog
export HOTRELOAD_XAML_LOG_MESSAGES=1

# Then launch IDE from this terminal
```

### Step 3: Check File Encoding (C# Hot Reload)

```bash
# Check if .cs files have UTF-8 BOM
file -I *.cs

# Should show: UTF-8 Unicode (with BOM)
# If not, re-save with BOM encoding in your IDE
```

### Step 4: VS Code Settings

Add to `.vscode/settings.json`:
```json
{
  "csharp.experimental.debug.hotReload": true,
  "csharp.debug.hotReloadOnSave": true,
  "csharp.debug.hotReloadVerbosity": "detailed"
}
```

### Step 5: Visual Studio Settings

1. **Tools > Options > Debugging > .NET/C++ Hot Reload**
2. Enable:
   - ✅ Enable Hot Reload
   - ✅ Apply on file save
3. Set logging verbosity to **Detailed**

---

## Testing Hot Reload

### Test XAML Hot Reload

1. Run app with F5 (Debug, debugger attached)
2. Open `MainPage.xaml`
3. Change `BackgroundColor="#512BD4"` to `BackgroundColor="#FF5733"`
4. Save file
5. **Expected**: Background changes IMMEDIATELY without restart

### Test C# Hot Reload

1. Run app with F5 (Debug, debugger attached)
2. Open `MainPage.xaml.cs`
3. Change `MESSAGE = "Hot reload is working! 🎉"` to a different message
4. Save file
5. Click the button in the app
6. **Expected**: New message appears WITHOUT restarting

---

## Common Issues & Solutions

### Issue: Nothing happens when I save

| Cause | Solution |
|-------|----------|
| Release configuration | Switch to Debug |
| Debugger not attached | Use F5 instead of Ctrl+F5 |
| File not saved | Press Ctrl+S / Cmd+S |
| C#: Code path not re-executed | Tap button, navigate again, etc. |

### Issue: "Unsupported edit" / "Rude edit"

These changes **require app restart**:
- Adding/removing methods, fields, properties
- Changing method signatures
- Modifying static constructors
- Changes to generics

**Solution**: Stick to method body changes for hot reload.

### Issue: XAML changes don't apply (iOS)

1. Set Linker to **Don't Link** in iOS build settings
2. Ensure config is named exactly **Debug**
3. Remove any `XamlCompilationOptions.Skip` attributes

### Issue: Changes apply but UI doesn't update

1. For C#: Re-trigger the code path
2. Check for cached binding values
3. Verify you're editing the correct target framework

---

## Diagnostic Output Locations

| IDE | Output Location |
|-----|-----------------|
| Visual Studio | View > Output > "Hot Reload" |
| VS Code | Output panel > "C# Hot Reload" |
| Log files | `$Microsoft_CodeAnalysis_EditAndContinue_LogDir/` |

---

## Framework-Specific Notes

### MauiReactor (v3+)

Add to `.csproj`:
```xml
<ItemGroup Condition="'$(Configuration)'=='Debug'">
  <RuntimeHostConfigurationOption Include="MauiReactor.HotReload" Value="true" Trim="false" />
</ItemGroup>
```

### C# Markup (CommunityToolkit.Maui.Markup)

1. Call `.UseMauiCommunityToolkitMarkup()` in `MauiProgram.cs`
2. Implement `ICommunityToolkitHotReloadHandler` on pages
3. Call `Build()` method in `OnHotReload()`

### Blazor Hybrid

- `.razor` and `.css` changes reload automatically
- `.razor.cs` uses standard C# Hot Reload rules
- Set `ASPNETCORE_ENVIRONMENT=Development` for verbose logging

---

## Full Diagnostic Bundle

Run this to collect diagnostic info:

```bash
# 1. Environment info
dotnet --info > dotnet-info.txt
dotnet workload list > workloads.txt

# 2. Build with binary log
dotnet build -bl:build.binlog -c Debug

# 3. Check encoding
find . -name "*.cs" -path "*/src/*" | head -20 | xargs file

# 4. Check hot reload env vars
env | grep -iE "(hotreload|editandcontinue|xamarin.*debug)" || echo "No vars set"
```

---

## References

- [Diagnosing Hot Reload (MAUI Wiki)](https://github.com/dotnet/maui/wiki/Diagnosing-Hot-Reload)
- [.NET Hot Reload in Visual Studio](https://learn.microsoft.com/visualstudio/debugger/hot-reload)
- [Supported Code Changes (C#)](https://learn.microsoft.com/visualstudio/debugger/supported-code-changes-csharp)
- [XAML Hot Reload for .NET MAUI](https://learn.microsoft.com/dotnet/maui/xaml/hot-reload)
