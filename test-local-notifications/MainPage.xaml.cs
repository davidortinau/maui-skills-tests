using Plugin.LocalNotification;

namespace TestLocalNotifications;

public partial class MainPage : ContentPage
{
	private int _notificationCount = 0;

	public MainPage()
	{
		InitializeComponent();
		
		// Subscribe to notification received events
		LocalNotificationCenter.Current.NotificationActionTapped += OnNotificationTapped;
	}

	private async void OnSendNowClicked(object? sender, EventArgs e)
	{
		_notificationCount++;
		
		var request = new NotificationRequest
		{
			NotificationId = _notificationCount,
			Title = "Immediate Notification",
			Description = $"This is notification #{_notificationCount} sent immediately!",
			BadgeNumber = _notificationCount
		};
		
		await LocalNotificationCenter.Current.Show(request);
		
		StatusLabel.Text = $"Sent notification #{_notificationCount}";
		SemanticScreenReader.Announce(StatusLabel.Text);
	}

	private async void OnScheduleClicked(object? sender, EventArgs e)
	{
		_notificationCount++;
		
		var request = new NotificationRequest
		{
			NotificationId = _notificationCount,
			Title = "Scheduled Notification",
			Description = $"This notification #{_notificationCount} was scheduled 5 seconds ago!",
			BadgeNumber = _notificationCount,
			Schedule = new NotificationRequestSchedule
			{
				NotifyTime = DateTime.Now.AddSeconds(5)
			}
		};
		
		await LocalNotificationCenter.Current.Show(request);
		
		StatusLabel.Text = $"Scheduled notification #{_notificationCount} for 5 seconds from now";
		SemanticScreenReader.Announce(StatusLabel.Text);
	}

	private void OnNotificationTapped(Plugin.LocalNotification.EventArgs.NotificationActionEventArgs e)
	{
		MainThread.BeginInvokeOnMainThread(() =>
		{
			NotificationResultLabel.Text = $"Notification tapped!\nTitle: {e.Request.Title}\nMessage: {e.Request.Description}";
			StatusLabel.Text = "Notification received and handled!";
		});
	}

	protected override void OnDisappearing()
	{
		base.OnDisappearing();
		LocalNotificationCenter.Current.NotificationActionTapped -= OnNotificationTapped;
	}
}
