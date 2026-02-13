# Custom Handlers Test Report

## Test: Borderless Entry Control

**Prompt:** "Customize the native Entry control to have a borderless look"

**Status:** ✅ PASS

**Build Command:**
```bash
export PATH="$PATH:/usr/local/share/dotnet" && dotnet build -f net10.0-maccatalyst
```

---

## Implementation Summary

### 1. Created BorderlessEntry Control (`Controls/BorderlessEntry.cs`)

A subclass of Entry used to identify which Entry controls should have the borderless customization applied:

```csharp
public class BorderlessEntry : Entry { }
```

### 2. Added Handler Mapper Customization (`MauiProgram.cs`)

Used `EntryHandler.Mapper.AppendToMapping` to customize the native Entry rendering:

```csharp
Microsoft.Maui.Handlers.EntryHandler.Mapper.AppendToMapping("NoBorder", (handler, view) =>
{
    // Only apply to BorderlessEntry, not all Entry controls
    if (view is not BorderlessEntry)
        return;

#if ANDROID
    handler.PlatformView.Background = null;
#elif IOS || MACCATALYST
    // For iOS and Mac Catalyst, UITextField uses UITextBorderStyle
    handler.PlatformView.BorderStyle = UIKit.UITextBorderStyle.None;
#elif WINDOWS
    handler.PlatformView.BorderThickness = new Microsoft.UI.Xaml.Thickness(0);
#endif
});
```

### 3. Updated MainPage (`MainPage.xaml`)

Added two Entry controls for comparison:
- **BorderlessEntry:** Custom control with borderless styling
- **Regular Entry:** Default Entry with standard platform borders

---

## Key Techniques Demonstrated

| Technique | Description |
|-----------|-------------|
| `AppendToMapping` | Adds customization after default mapper action |
| Instance-specific customization | Uses subclass check (`view is not BorderlessEntry`) to apply only to specific instances |
| Platform-specific code | Uses `#if` directives for platform-specific native API calls |
| `handler.PlatformView` | Accesses the underlying native control (UITextField on iOS/Mac Catalyst) |

---

## Files Modified

| File | Change |
|------|--------|
| `Controls/BorderlessEntry.cs` | Created - Entry subclass for targeted customization |
| `MauiProgram.cs` | Added `AppendToMapping` handler customization |
| `MainPage.xaml` | Updated UI with both entry types for comparison |
| `MainPage.xaml.cs` | Simplified code-behind with text change handlers |

---

## Platform Notes

- **Mac Catalyst:** Uses `UIKit.UITextBorderStyle.None` (Mac Catalyst is built on UIKit, not AppKit)
- **iOS:** Same as Mac Catalyst - `UITextField.BorderStyle = UITextBorderStyle.None`
- **Android:** Sets `Background = null` on the native `EditText`
- **Windows:** Sets `BorderThickness = 0` on the native control

---

## Build Output

```
Build succeeded in 5.1s
```
