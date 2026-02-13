namespace TestHotReload;

/// <summary>
/// Hot Reload Test Page
/// 
/// ╔══════════════════════════════════════════════════════════════════════════════╗
/// ║                    C# HOT RELOAD TEST                                         ║
/// ╠══════════════════════════════════════════════════════════════════════════════╣
/// ║  1. Run app with F5 (debugger attached) in Debug configuration                ║
/// ║  2. Change the MESSAGE constant below to a new value                          ║
/// ║  3. Save this file (Ctrl+S / Cmd+S)                                           ║
/// ║  4. Click the button to re-trigger OnCounterClicked                           ║
/// ║  5. The new message should appear WITHOUT restarting the app                  ║
/// ║                                                                               ║
/// ║  NOTE: C# Hot Reload only applies when you re-execute the changed code!       ║
/// ║  Unlike XAML, you must trigger the code path again (e.g., tap button).        ║
/// ╚══════════════════════════════════════════════════════════════════════════════╝
/// </summary>
public partial class MainPage : ContentPage
{
    // ═══════════════════════════════════════════════════════════════════════════
    // C# HOT RELOAD TEST: Change this message and save, then click button
    // ═══════════════════════════════════════════════════════════════════════════
    private const string MESSAGE = "Hot reload is working! 🎉";
    
    private int _count = 0;

    public MainPage()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Button click handler - tests C# Hot Reload.
    /// 
    /// To test C# Hot Reload:
    /// 1. Change the MESSAGE constant above
    /// 2. Save this file
    /// 3. Click the button - you should see your new message
    /// 
    /// If the new message appears WITHOUT restarting the app, C# Hot Reload is working!
    /// </summary>
    private void OnCounterClicked(object? sender, EventArgs e)
    {
        _count++;

        // Update counter display
        CounterLabel.Text = $"Counter: {_count}";

        // Show timestamp to prove code was re-executed
        // Change the format string to test C# hot reload
        var timestamp = DateTime.Now.ToString("HH:mm:ss.fff");
        TimestampLabel.Text = $"Last click: {timestamp} - {MESSAGE}";

        // Announce for accessibility
        SemanticScreenReader.Announce($"Counter is now {_count}");
    }
}
