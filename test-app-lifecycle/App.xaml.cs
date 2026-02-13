using Microsoft.Extensions.DependencyInjection;

namespace TestAppLifecycle;

public partial class App : Application
{
	// Event to notify UI of lifecycle changes
	public static event Action<string>? LifecycleEventOccurred;

	public App()
	{
		InitializeComponent();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		var window = new Window(new AppShell());

		// Subscribe to Window lifecycle events
		window.Created += (s, e) => OnLifecycleEvent("Window Created");
		window.Activated += (s, e) => OnLifecycleEvent("Window Activated");
		window.Deactivated += (s, e) => OnLifecycleEvent("Window Deactivated");
		window.Stopped += (s, e) => 
		{
			OnLifecycleEvent("Window Stopped");
			SaveState();
		};
		window.Resumed += (s, e) => 
		{
			OnLifecycleEvent("Window Resumed");
			RestoreState();
		};
		window.Destroying += (s, e) => OnLifecycleEvent("Window Destroying");

		return window;
	}

	// App-level lifecycle overrides
	protected override void OnSleep()
	{
		base.OnSleep();
		OnLifecycleEvent("App OnSleep");
		SaveState();
	}

	protected override void OnResume()
	{
		base.OnResume();
		OnLifecycleEvent("App OnResume");
		RestoreState();
	}

	private void SaveState()
	{
		// Save current counter value and timestamp
		var counterValue = Preferences.Get("counter_value", 0);
		Preferences.Set("last_saved_counter", counterValue);
		Preferences.Set("last_background_time", DateTime.Now.ToString("HH:mm:ss"));
		OnLifecycleEvent($"State Saved: counter={counterValue}");
	}

	private void RestoreState()
	{
		var savedCounter = Preferences.Get("last_saved_counter", 0);
		var savedTime = Preferences.Get("last_background_time", "never");
		OnLifecycleEvent($"State Restored: counter={savedCounter}, saved at {savedTime}");
	}

	private static void OnLifecycleEvent(string eventName)
	{
		var timestamp = DateTime.Now.ToString("HH:mm:ss.fff");
		LifecycleEventOccurred?.Invoke($"[{timestamp}] {eventName}");
	}
}