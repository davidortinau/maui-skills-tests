namespace TestShellNavigation;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
		
		// Register routes for programmatic navigation
		Routing.RegisterRoute("settingsdetails", typeof(SettingsPage));
	}
}
