namespace TestPushNotifications.Services;

using System.Net.Http.Json;
using System.Text.Json;

public class PushNotificationService : IPushNotificationService
{
    static readonly JsonSerializerOptions _json = new(JsonSerializerDefaults.Web);
    readonly HttpClient _http;
    public string Token { get; set; } = "";

    public PushNotificationService()
    {
        _http = new HttpClient { BaseAddress = new Uri(PushConfig.BackendServiceEndpoint) };
        _http.DefaultRequestHeaders.Add("apikey", PushConfig.ApiKey);
    }

    public async Task RegisterAsync(CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(Token)) return;
        
        var installation = new
        {
            installationId = GetInstallationId(),
            platform = DeviceInfo.Platform == DevicePlatform.Android ? "fcmv1" : "apns",
            pushChannel = Token,
            tags = new[] { $"user:{GetUserId()}" }
        };
        
        try
        {
            await _http.PutAsJsonAsync("api/notifications/installations", installation, _json, ct);
        }
        catch (Exception ex)
        {
            // Log but don't crash - push registration failures shouldn't break the app
            System.Diagnostics.Debug.WriteLine($"Push registration failed: {ex.Message}");
        }
    }

    public async Task DeregisterAsync(CancellationToken ct = default)
    {
        try
        {
            await _http.DeleteAsync($"api/notifications/installations/{GetInstallationId()}", ct);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Push deregistration failed: {ex.Message}");
        }
    }

    string GetInstallationId()
    {
        var id = Preferences.Get("installation_id", string.Empty);
        if (string.IsNullOrEmpty(id))
        {
            id = Guid.NewGuid().ToString();
            Preferences.Set("installation_id", id);
        }
        return id;
    }

    string GetUserId() => "default-user"; // Replace with your auth identity.
}
