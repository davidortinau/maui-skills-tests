namespace TestDependencyInjection;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
		
		// Register route for DI resolution via Shell navigation
		Routing.RegisterRoute(nameof(MainPage), typeof(MainPage));
	}
}
