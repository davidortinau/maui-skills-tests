namespace TestAspire.Services;

/// <summary>
/// Weather forecast data model matching the Aspire API response.
/// </summary>
public record WeatherForecast(
    DateOnly Date,
    int TemperatureC,
    string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
