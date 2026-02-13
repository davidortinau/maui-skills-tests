using Microsoft.Extensions.Logging;
using TestAspire.Services;

namespace TestAspire;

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

		// Configure HttpClient for Aspire backend API
		// MAUI cannot use Aspire service discovery URIs - needs real endpoints
		builder.Services.AddHttpClient<IWeatherApiClient, WeatherApiClient>(client =>
		{
			client.BaseAddress = new Uri(ApiConfig.BaseUrl);
		})
#if ANDROID && DEBUG
		// Android emulator doesn't trust .NET dev certificate - bypass for local dev only
		.ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
		{
			ServerCertificateCustomValidationCallback = (_, _, _, _) => true
		})
#endif
		;

		// Register MainPage for DI
		builder.Services.AddTransient<MainPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
