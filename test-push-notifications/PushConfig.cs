namespace TestPushNotifications;

public static class PushConfig
{
    // GOTCHA: trailing slash required — HttpClient.BaseAddress must end with "/".
    // TODO: Replace with your actual backend URL when deployed
    public const string BackendServiceEndpoint = "https://your-backend.azurewebsites.net/";
    
    // TODO: Replace with your API key (same as configured in backend appsettings.json)
    public const string ApiKey = "your-api-key-here";
}
