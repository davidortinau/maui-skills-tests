using System.Text;

namespace TestAppLifecycle;

public partial class MainPage : ContentPage
{
	private int _count = 0;
	private readonly StringBuilder _eventLog = new();
	private const string CounterKey = "counter_value";

	public MainPage()
	{
		InitializeComponent();

		// Subscribe to lifecycle events from App
		App.LifecycleEventOccurred += OnLifecycleEvent;

		// Restore counter state on startup
		_count = Preferences.Get(CounterKey, 0);
		UpdateCounterDisplay();
		
		AddLogEntry($"[{DateTime.Now:HH:mm:ss.fff}] MainPage Initialized - Counter restored: {_count}");
	}

	private void OnLifecycleEvent(string eventMessage)
	{
		// Ensure UI updates happen on main thread
		MainThread.BeginInvokeOnMainThread(() =>
		{
			AddLogEntry(eventMessage);
		});
	}

	private void AddLogEntry(string message)
	{
		_eventLog.AppendLine(message);
		EventLogLabel.Text = _eventLog.ToString();
		
		// Auto-scroll to bottom
		LogScrollView.ScrollToAsync(0, EventLogLabel.Height, false);
	}

	private void OnCounterClicked(object? sender, EventArgs e)
	{
		_count++;
		UpdateCounterDisplay();
		
		// Save counter value to Preferences immediately
		Preferences.Set(CounterKey, _count);
		
		AddLogEntry($"[{DateTime.Now:HH:mm:ss.fff}] Counter updated: {_count} (auto-saved)");
	}

	private void UpdateCounterDisplay()
	{
		CounterBtn.Text = $"Count: {_count}";
		StateLabel.Text = $"Current count: {_count} | Last saved at: {Preferences.Get("last_background_time", "not yet")}";
	}

	private void OnClearClicked(object? sender, EventArgs e)
	{
		_count = 0;
		Preferences.Set(CounterKey, 0);
		Preferences.Remove("last_background_time");
		Preferences.Remove("last_saved_counter");
		UpdateCounterDisplay();
		AddLogEntry($"[{DateTime.Now:HH:mm:ss.fff}] Counter and state cleared");
	}

	private void OnClearLogClicked(object? sender, EventArgs e)
	{
		_eventLog.Clear();
		EventLogLabel.Text = "Log cleared...";
	}

	protected override void OnDisappearing()
	{
		base.OnDisappearing();
		App.LifecycleEventOccurred -= OnLifecycleEvent;
	}
}
