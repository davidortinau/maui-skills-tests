using Foundation;
using UIKit;
using UserNotifications;
using TestPushNotifications.Services;

namespace TestPushNotifications;

[Register("AppDelegate")]
public class AppDelegate : MauiUIApplicationDelegate
{
	protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();

	public override bool FinishedLaunching(UIApplication application, NSDictionary? launchOptions)
	{
		var result = base.FinishedLaunching(application, launchOptions);
		
		// Request notification permission (Mac Catalyst uses same APNS system as iOS)
		UNUserNotificationCenter.Current.RequestAuthorization(
			UNAuthorizationOptions.Alert | UNAuthorizationOptions.Badge | UNAuthorizationOptions.Sound,
			(granted, _) =>
			{
				if (granted)
					InvokeOnMainThread(UIApplication.SharedApplication.RegisterForRemoteNotifications);
			});
		
		return result;
	}

	[Export("application:didRegisterForRemoteNotificationsWithDeviceToken:")]
	public void RegisteredForRemoteNotifications(UIApplication application, NSData deviceToken)
	{
		var token = BitConverter.ToString(deviceToken.ToArray()).Replace("-", "").ToLowerInvariant();
		var svc = IPlatformApplication.Current?.Services.GetService<IPushNotificationService>();
		if (svc is null) return;
		svc.Token = token;
		_ = svc.RegisterAsync();
	}

	[Export("application:didFailToRegisterForRemoteNotificationsWithError:")]
	public void FailedToRegisterForRemoteNotifications(UIApplication application, NSError error)
	{
		System.Diagnostics.Debug.WriteLine($"Failed to register for remote notifications: {error.LocalizedDescription}");
	}

	[Export("application:didReceiveRemoteNotification:fetchCompletionHandler:")]
	public void ReceivedRemoteNotification(UIApplication application,
		NSDictionary userInfo, Action<UIBackgroundFetchResult> completionHandler)
	{
		completionHandler(UIBackgroundFetchResult.NewData);
	}
}
