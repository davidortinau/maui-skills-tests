namespace TestSpeechToText;

public partial class AppShell : Shell
{
	public AppShell(IServiceProvider serviceProvider)
	{
		InitializeComponent();
		
		// Register the route with DI-resolved page
		Routing.RegisterRoute("MainPage", typeof(MainPage));
		
		// Set up the main content
		var mainPage = serviceProvider.GetRequiredService<MainPage>();
		Items[0].Items[0].Items[0].Content = mainPage;
	}
}
