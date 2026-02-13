using Microsoft.Extensions.DependencyInjection;

namespace TestPlatformInvoke;

public partial class AppShell : Shell
{
	public AppShell(IServiceProvider serviceProvider)
	{
		InitializeComponent();
		
		// Set MainPage content from DI to enable constructor injection
		var shellContent = (ShellContent)Items[0].Items[0].Items[0];
		shellContent.Content = serviceProvider.GetRequiredService<MainPage>();
	}
}
