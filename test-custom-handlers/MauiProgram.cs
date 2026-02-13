using Microsoft.Extensions.Logging;
using TestCustomHandlers.Controls;

namespace TestCustomHandlers;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		// Customize the EntryHandler to remove borders for BorderlessEntry instances
		Microsoft.Maui.Handlers.EntryHandler.Mapper.AppendToMapping("NoBorder", (handler, view) =>
		{
			// Only apply to BorderlessEntry, not all Entry controls
			if (view is not BorderlessEntry)
				return;

#if ANDROID
			handler.PlatformView.Background = null;
#elif IOS || MACCATALYST
			// For iOS and Mac Catalyst, UITextField uses UITextBorderStyle
			handler.PlatformView.BorderStyle = UIKit.UITextBorderStyle.None;
#elif WINDOWS
			handler.PlatformView.BorderThickness = new Microsoft.UI.Xaml.Thickness(0);
#endif
		});

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
