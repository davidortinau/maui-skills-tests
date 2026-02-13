using System.Net.Http.Json;

namespace TestAspire.Services;

/// <summary>
/// HttpClient-based implementation for calling Aspire-hosted weather API.
/// </summary>
public class WeatherApiClient : IWeatherApiClient
{
    private readonly HttpClient _http;

    public WeatherApiClient(HttpClient http) => _http = http;

    public async Task<WeatherForecast[]?> GetForecastAsync(CancellationToken ct = default)
    {
        return await _http.GetFromJsonAsync<WeatherForecast[]>(
            "/weatherforecast", ct);
    }
}
