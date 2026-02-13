using Android.App;
using Android.Content.PM;
using Microsoft.Identity.Client;

namespace TestAuthentication.Platforms.Android;

/// <summary>
/// MSAL callback activity for handling authentication redirects from Microsoft Entra ID
/// </summary>
[Activity(NoHistory = true, LaunchMode = LaunchMode.SingleTop, Exported = true)]
[IntentFilter(
    new[] { global::Android.Content.Intent.ActionView },
    Categories = new[] { global::Android.Content.Intent.CategoryDefault, global::Android.Content.Intent.CategoryBrowsable },
    DataScheme = "msalYOUR-CLIENT-ID",
    DataHost = "auth")]
public class MsalAuthenticationCallbackActivity : BrowserTabActivity
{
}
