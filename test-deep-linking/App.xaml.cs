using Microsoft.Extensions.DependencyInjection;

namespace TestDeepLinking;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(new AppShell());
	}

	// Handle incoming deep links (custom URL scheme)
	protected override async void OnAppLinkRequestReceived(Uri uri)
	{
		base.OnAppLinkRequestReceived(uri);

		if (uri is null)
			return;

		// Parse the incoming URL and navigate to the appropriate page
		var route = MapUriToRoute(uri);
		
		// Ensure Shell is ready before navigating
		await MainThread.InvokeOnMainThreadAsync(async () =>
		{
			// Small delay to ensure Shell is fully initialized
			await Task.Delay(100);
			await Shell.Current.GoToAsync(route);
		});
	}

	// Map incoming URI to Shell route with query parameters
	private static string MapUriToRoute(Uri uri)
	{
		var path = uri.AbsolutePath.Trim('/');
		var segments = path.Split('/', StringSplitOptions.RemoveEmptyEntries);

		// Parse query parameters
		var queryParams = System.Web.HttpUtility.ParseQueryString(uri.Query);
		var id = queryParams["id"] ?? string.Empty;
		var name = queryParams["name"] ?? string.Empty;

		// Build route based on path
		return segments switch
		{
			// testdeeplinking://details?id=123&name=Test
			["details"] => $"details?url={Uri.EscapeDataString(uri.ToString())}&id={Uri.EscapeDataString(id)}&name={Uri.EscapeDataString(name)}",
			
			// testdeeplinking://item/123 -> extract ID from path
			["item", var itemId] => $"details?url={Uri.EscapeDataString(uri.ToString())}&id={Uri.EscapeDataString(itemId)}&name=",
			
			// Default: navigate to details with the full URL
			_ => $"details?url={Uri.EscapeDataString(uri.ToString())}&id=&name="
		};
	}
}