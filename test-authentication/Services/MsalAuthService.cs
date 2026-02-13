using Microsoft.Identity.Client;

namespace TestAuthentication.Services;

/// <summary>
/// Microsoft Entra ID authentication service using MSAL
/// </summary>
public class MsalAuthService : IAuthService
{
    // Placeholder values - replace with actual Entra ID app registration values
    private const string ClientId = "YOUR-CLIENT-ID";
    private const string TenantId = "YOUR-TENANT-ID";
    private const string Authority = $"https://login.microsoftonline.com/{TenantId}";
    
    // Scopes for Microsoft Graph API access
    private static readonly string[] Scopes = ["User.Read"];
    
    private readonly IPublicClientApplication _msalClient;
    private string? _cachedAccessToken;
    private string? _cachedUserName;

    public MsalAuthService()
    {
        _msalClient = PublicClientApplicationBuilder
            .Create(ClientId)
            .WithAuthority(Authority)
            .WithRedirectUri(GetRedirectUri())
#if IOS || MACCATALYST
            .WithIosKeychainSecurityGroup("com.companyname.testauthentication")
#endif
            .Build();
    }

    public bool IsAuthenticated => !string.IsNullOrEmpty(_cachedAccessToken);

    public async Task<AuthResult> LoginAsync(CancellationToken ct = default)
    {
        try
        {
            // Try to acquire token silently first (cached)
            var accounts = await _msalClient.GetAccountsAsync();
            AuthenticationResult? result = null;

            if (accounts.Any())
            {
                try
                {
                    result = await _msalClient
                        .AcquireTokenSilent(Scopes, accounts.FirstOrDefault())
                        .ExecuteAsync(ct);
                }
                catch (MsalUiRequiredException)
                {
                    // Silent auth failed, need interactive login
                }
            }

            // If silent auth failed or no cached account, do interactive login
            if (result == null)
            {
                result = await _msalClient
                    .AcquireTokenInteractive(Scopes)
#if ANDROID
                    .WithParentActivityOrWindow(Platform.CurrentActivity)
#endif
                    .ExecuteAsync(ct);
            }

            _cachedAccessToken = result.AccessToken;
            _cachedUserName = result.Account?.Username;

            return new AuthResult(
                Success: true,
                AccessToken: result.AccessToken,
                UserName: result.Account?.Username);
        }
        catch (MsalClientException ex) when (ex.ErrorCode == "authentication_canceled")
        {
            return new AuthResult(false, ErrorMessage: "Login cancelled by user.");
        }
        catch (Exception ex)
        {
            return new AuthResult(false, ErrorMessage: $"Login failed: {ex.Message}");
        }
    }

    public async Task LogoutAsync()
    {
        var accounts = await _msalClient.GetAccountsAsync();
        foreach (var account in accounts)
        {
            await _msalClient.RemoveAsync(account);
        }

        _cachedAccessToken = null;
        _cachedUserName = null;
    }

    public Task<string?> GetAccessTokenAsync()
    {
        return Task.FromResult(_cachedAccessToken);
    }

    private static string GetRedirectUri()
    {
        // Platform-specific redirect URIs for MSAL
#if ANDROID
        return $"msal{ClientId}://auth";
#elif IOS || MACCATALYST
        return $"msalYOUR-CLIENT-ID://auth";
#elif WINDOWS
        return "https://login.microsoftonline.com/common/oauth2/nativeclient";
#else
        return $"msal{ClientId}://auth";
#endif
    }
}
