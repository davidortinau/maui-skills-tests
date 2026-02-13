using Microsoft.Extensions.Logging;
using TestRestApi.Services;

namespace TestRestApi;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		// Register HttpClient with base address
		builder.Services.AddSingleton(sp => new HttpClient
		{
			BaseAddress = new Uri("https://jsonplaceholder.typicode.com/")
		});

		// Register API service
		builder.Services.AddSingleton<IPostApiService, PostApiService>();

		// Register MainPage for DI
		builder.Services.AddSingleton<MainPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
