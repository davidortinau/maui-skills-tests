namespace TestTheming;

public partial class MainPage : ContentPage
{
	int count = 0;

	public MainPage()
	{
		InitializeComponent();
		
		// Detect and display current system theme
		UpdateThemeStatus();
		
		// Subscribe to theme changes
		if (Application.Current != null)
		{
			Application.Current.RequestedThemeChanged += OnRequestedThemeChanged;
		}
	}

	private void OnRequestedThemeChanged(object? sender, AppThemeChangedEventArgs e)
	{
		UpdateThemeStatus();
	}

	private void UpdateThemeStatus()
	{
		if (Application.Current == null) return;

		// Detect system theme using Application.Current.RequestedTheme
		AppTheme systemTheme = Application.Current.RequestedTheme;
		AppTheme userTheme = Application.Current.UserAppTheme;
		
		// Determine actual active theme
		AppTheme activeTheme = userTheme != AppTheme.Unspecified ? userTheme : systemTheme;
		
		ThemeStatusLabel.Text = $"Active Theme: {activeTheme}";
		SystemThemeLabel.Text = $"System Theme: {systemTheme} | Override: {(userTheme == AppTheme.Unspecified ? "None" : userTheme.ToString())}";
		
		// Update switch state without triggering event
		ThemeSwitch.Toggled -= OnThemeSwitchToggled;
		ThemeSwitch.IsToggled = activeTheme == AppTheme.Dark;
		ThemeSwitch.Toggled += OnThemeSwitchToggled;
	}

	private void OnThemeSwitchToggled(object? sender, ToggledEventArgs e)
	{
		if (Application.Current == null) return;

		// Manually toggle theme by overriding UserAppTheme
		Application.Current.UserAppTheme = e.Value ? AppTheme.Dark : AppTheme.Light;
		UpdateThemeStatus();
	}

	private void OnFollowSystemClicked(object? sender, EventArgs e)
	{
		if (Application.Current == null) return;

		// Reset to follow the system theme
		Application.Current.UserAppTheme = AppTheme.Unspecified;
		UpdateThemeStatus();
	}

	private void OnCounterClicked(object? sender, EventArgs e)
	{
		count++;

		if (count == 1)
			CounterBtn.Text = $"Clicked {count} time";
		else
			CounterBtn.Text = $"Clicked {count} times";

		SemanticScreenReader.Announce(CounterBtn.Text);
	}
}
