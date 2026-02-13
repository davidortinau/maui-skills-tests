namespace TestDeepLinking;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();

		// Register routes for deep linking navigation
		Routing.RegisterRoute("details", typeof(DetailsPage));
	}
}
