namespace TestAuthentication.Services;

/// <summary>
/// Authentication service interface for Microsoft Entra ID (Azure AD)
/// </summary>
public interface IAuthService
{
    Task<AuthResult> LoginAsync(CancellationToken ct = default);
    Task LogoutAsync();
    Task<string?> GetAccessTokenAsync();
    bool IsAuthenticated { get; }
}

public record AuthResult(bool Success, string? AccessToken = null, string? UserName = null, string? ErrorMessage = null);
