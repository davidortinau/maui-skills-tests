namespace TestAspire.Services;

/// <summary>
/// Client interface for consuming the Aspire-hosted weather API.
/// </summary>
public interface IWeatherApiClient
{
    /// <summary>
    /// Gets weather forecast data from the Aspire backend.
    /// </summary>
    Task<WeatherForecast[]?> GetForecastAsync(CancellationToken ct = default);
}
