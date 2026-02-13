# App Lifecycle Test Report

## Test Prompt
"Save my app state when it goes to the background"

## Implementation Summary

This test demonstrates .NET MAUI app lifecycle management with state preservation, implementing both app-level and window-level lifecycle handling.

### Features Implemented

1. **App-level lifecycle overrides** (`App.xaml.cs`)
   - `OnSleep()` - Called when app goes to background
   - `OnResume()` - Called when app returns from background

2. **Window lifecycle event handlers** (`App.xaml.cs`)
   - `Created` - Window initialized
   - `Activated` - Window gains focus
   - `Deactivated` - Window loses focus
   - `Stopped` - Window backgrounded
   - `Resumed` - Window returns from background
   - `Destroying` - Window being torn down

3. **State persistence using Preferences**
   - Counter value saved on background (`counter_value`)
   - Timestamp of last save (`last_background_time`)
   - State restored automatically on resume

4. **UI displaying lifecycle events**
   - Real-time event log with timestamps
   - Counter with state persistence demo
   - Clear buttons for log and state

## Files Modified

| File | Changes |
|------|---------|
| `App.xaml.cs` | Added `OnSleep`/`OnResume` overrides, Window event handlers, state save/restore logic |
| `MainPage.xaml` | New UI with counter, state label, and lifecycle event log |
| `MainPage.xaml.cs` | Event subscription, counter persistence, log display |

## Build Result

```
✅ Build succeeded (net10.0-maccatalyst)
```

## How to Test

1. Run the app on Mac Catalyst
2. Click the counter button several times
3. Background the app (Cmd+H or switch to another app)
4. Check the lifecycle event log shows "Window Stopped", "App OnSleep", "State Saved"
5. Return to the app
6. Verify "Window Resumed", "App OnResume", "State Restored" events appear
7. Counter value should persist across background/resume cycles

## Key Implementation Details

### State Preservation Pattern
```csharp
protected override void OnSleep()
{
    base.OnSleep();
    Preferences.Set("counter_value", _count);
    Preferences.Set("last_background_time", DateTime.Now.ToString());
}

protected override void OnResume()
{
    base.OnResume();
    _count = Preferences.Get("counter_value", 0);
}
```

### Window Event Subscription (CreateWindow pattern)
```csharp
protected override Window CreateWindow(IActivationState? activationState)
{
    var window = base.CreateWindow(activationState);
    window.Stopped += (s, e) => SaveState();
    window.Resumed += (s, e) => RestoreState();
    return window;
}
```

## Platform Lifecycle Mapping (Mac Catalyst)

| Window Event | UIKit Callback |
|--------------|----------------|
| Created | WillFinishLaunching / SceneWillConnect |
| Activated | DidBecomeActive |
| Deactivated | WillResignActive |
| Stopped | DidEnterBackground |
| Resumed | WillEnterForeground |
| Destroying | WillTerminate |

## Notes

- `Resumed` only fires when returning from `Stopped` state, never on first launch
- `Deactivated` can fire without `Stopped` (e.g., when a dialog appears)
- State is saved both on `OnSleep` and `Window.Stopped` for redundancy
- Preferences provides simple key-value storage suitable for small state data
