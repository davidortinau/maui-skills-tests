namespace TestAspire.Services;

/// <summary>
/// Configuration for Aspire backend API endpoints.
/// MAUI apps cannot use Aspire service discovery URIs (https+http://apiservice)
/// and need real network-reachable endpoints.
/// </summary>
public static class ApiConfig
{
    /// <summary>
    /// Base URL for the Aspire-hosted API service.
    /// Development: Points to local Aspire service
    /// Production: Points to deployed Azure Container App, App Service, etc.
    /// </summary>
    public static string BaseUrl =>
#if DEBUG
        DeviceInfo.Platform == DevicePlatform.Android
            ? "https://10.0.2.2:7001"   // Android emulator → host loopback
            : "https://localhost:7001"   // iOS sim, Mac Catalyst, Windows
#else
        "https://myapi.azurecontainerapps.io"
#endif
    ;
}
