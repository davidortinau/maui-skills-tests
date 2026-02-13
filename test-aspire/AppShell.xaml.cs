namespace TestAspire;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();

		// Register route for DI-resolved navigation
		Routing.RegisterRoute(nameof(MainPage), typeof(MainPage));
	}
}
