# MAUI-Aspire Skill Test Report

## Test: Connect MAUI app to Aspire backend

**Status:** ✅ BUILD-ONLY VALIDATION PASSED

**Build Command:**
```bash
export PATH="$PATH:/usr/local/share/dotnet" && dotnet build -f net10.0-maccatalyst
```

**Result:** Build succeeded with 3 minor warnings (Frame obsolete, DisplayAlert obsolete)

---

## Implementation Summary

### Files Created

| File | Purpose |
|------|---------|
| `Services/ApiConfig.cs` | Platform-aware base URL configuration (10.0.2.2 for Android, localhost for others) |
| `Services/IWeatherApiClient.cs` | Client interface for weather API |
| `Services/WeatherApiClient.cs` | HttpClient-based implementation |
| `Services/WeatherForecast.cs` | Data model matching Aspire API response |
| `Resources/Raw/appsettings.json` | Endpoint configuration |

### Files Modified

| File | Changes |
|------|---------|
| `MauiProgram.cs` | Added HttpClient DI registration with typed client, Android SSL bypass for dev |
| `MainPage.xaml` | UI for testing API calls with loading indicator and results display |
| `MainPage.xaml.cs` | API call logic with error handling for expected connection failures |
| `AppShell.xaml.cs` | Route registration for DI |
| `TestAspire.csproj` | Added `Microsoft.Extensions.Http` package |

---

## Key Skill Patterns Demonstrated

### 1. Platform-Specific Networking
```csharp
public static string BaseUrl =>
#if DEBUG
    DeviceInfo.Platform == DevicePlatform.Android
        ? "https://10.0.2.2:7001"   // Android emulator → host loopback
        : "https://localhost:7001"   // iOS sim, Mac Catalyst, Windows
#else
    "https://myapi.azurecontainerapps.io"
#endif
```

### 2. HttpClient DI with Typed Client
```csharp
builder.Services.AddHttpClient<IWeatherApiClient, WeatherApiClient>(client =>
{
    client.BaseAddress = new Uri(ApiConfig.BaseUrl);
});
```

### 3. Android SSL Certificate Bypass (Debug Only)
```csharp
#if ANDROID && DEBUG
.ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
{
    ServerCertificateCustomValidationCallback = (_, _, _, _) => true
})
#endif
```

---

## Limitations (BUILD-ONLY Validation)

⚠️ **No Aspire AppHost available** - API calls will fail at runtime until:
1. An Aspire AppHost project is created
2. `aspire run` starts the backend services
3. API endpoint is accessible at configured URL

The app includes user-friendly error messaging explaining this expected behavior.

---

## To Test with Real Aspire Backend

1. Create Aspire solution with AppHost and API service
2. Run `aspire run` or `dotnet run` in AppHost directory
3. Note API endpoint from Aspire dashboard
4. Update `ApiConfig.BaseUrl` if endpoint differs from default
5. Run MAUI app and tap "Fetch Weather from Aspire API"

---

## Skill Coverage

| Skill Section | Covered |
|--------------|---------|
| Service Discovery for MAUI | ✅ Configuration-based approach |
| HttpClient Setup | ✅ Typed client with DI |
| Platform-Specific Networking | ✅ Android 10.0.2.2 handling |
| Android HTTPS with dev certs | ✅ SSL bypass in DEBUG |
| Authentication (Entra ID) | ❌ Out of scope (separate skill) |
| Blazor Hybrid | ❌ Not applicable |
