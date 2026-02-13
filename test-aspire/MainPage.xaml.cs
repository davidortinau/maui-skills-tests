using TestAspire.Services;

namespace TestAspire;

public partial class MainPage : ContentPage
{
	private readonly IWeatherApiClient _weatherApi;

	public MainPage()
	{
		InitializeComponent();

		// Resolve service from DI container
		_weatherApi = Application.Current!.Handler!.MauiContext!.Services.GetRequiredService<IWeatherApiClient>();

		// Display the configured API endpoint
		ApiEndpointLabel.Text = $"API Endpoint: {ApiConfig.BaseUrl}";
	}

	private async void OnFetchWeatherClicked(object? sender, EventArgs e)
	{
		// Show loading state
		FetchWeatherBtn.IsEnabled = false;
		LoadingIndicator.IsVisible = true;
		LoadingIndicator.IsRunning = true;
		StatusLabel.Text = "Calling Aspire API...";
		ResultsFrame.IsVisible = false;

		try
		{
			var forecasts = await _weatherApi.GetForecastAsync();

			if (forecasts is { Length: > 0 })
			{
				// Clear previous results (keep header)
				while (ResultsStack.Children.Count > 1)
					ResultsStack.Children.RemoveAt(1);

				// Display forecast data
				foreach (var forecast in forecasts)
				{
					ResultsStack.Children.Add(new Label
					{
						Text = $"{forecast.Date:MMM dd}: {forecast.TemperatureC}°C ({forecast.TemperatureF}°F) - {forecast.Summary}",
						FontSize = 14
					});
				}

				ResultsFrame.IsVisible = true;
				StatusLabel.Text = $"✅ Success! Loaded {forecasts.Length} forecasts";
				StatusLabel.TextColor = Colors.Green;
			}
			else
			{
				StatusLabel.Text = "⚠️ API returned empty data";
				StatusLabel.TextColor = Colors.Orange;
			}
		}
		catch (HttpRequestException ex)
		{
			StatusLabel.Text = $"❌ Connection failed: {ex.Message}";
			StatusLabel.TextColor = Colors.Red;

			// Expected without Aspire backend running
			await DisplayAlert(
				"Connection Failed",
				$"Could not connect to Aspire backend at {ApiConfig.BaseUrl}\n\n" +
				"This is expected behavior without Aspire AppHost running.\n\n" +
				"To test with a real backend:\n" +
				"1. Create an Aspire AppHost project\n" +
				"2. Run 'aspire run' to start services\n" +
				"3. Note the API endpoint from dashboard\n" +
				"4. Update ApiConfig.BaseUrl if needed",
				"OK");
		}
		catch (Exception ex)
		{
			StatusLabel.Text = $"❌ Error: {ex.Message}";
			StatusLabel.TextColor = Colors.Red;
		}
		finally
		{
			FetchWeatherBtn.IsEnabled = true;
			LoadingIndicator.IsVisible = false;
			LoadingIndicator.IsRunning = false;
		}
	}
}
