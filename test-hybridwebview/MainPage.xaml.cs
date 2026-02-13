namespace TestHybridWebView;

public partial class MainPage : ContentPage
{
    private readonly List<string> _results = new();
    private JsBridge? _jsBridge;

    public MainPage()
    {
        InitializeComponent();
        
        // Set up the JS bridge after the page is loaded
        hybridWebView.Loaded += OnHybridWebViewLoaded;
    }

    private void OnHybridWebViewLoaded(object? sender, EventArgs e)
    {
        // Create bridge with callback to log results to UI
        _jsBridge = new JsBridge(LogResult);
        
        // Register the bridge so JS can call C# methods
        hybridWebView.SetInvokeJavaScriptTarget(_jsBridge);
        
        LogResult("HybridWebView loaded and bridge registered");
    }

    /// <summary>
    /// C# → JS: Call addNumbers function
    /// </summary>
    private async void OnCallJsAddNumbers(object? sender, EventArgs e)
    {
        try
        {
            LogResult("C#: Calling JS addNumbers(5, 7)...");
            
            var result = await hybridWebView.InvokeJavaScriptAsync<int>(
                "addNumbers",
                HybridJsonContext.Default.Int32,
                [5, 7],
                [HybridJsonContext.Default.Int32, HybridJsonContext.Default.Int32]);
            
            LogResult($"C#: JS addNumbers returned: {result}");
        }
        catch (Exception ex)
        {
            LogResult($"C# Error: {ex.Message}");
        }
    }

    /// <summary>
    /// C# → JS: Call greetPerson function
    /// </summary>
    private async void OnCallJsGreetPerson(object? sender, EventArgs e)
    {
        try
        {
            LogResult("C#: Calling JS greetPerson(\"MAUI\")...");
            
            var result = await hybridWebView.InvokeJavaScriptAsync<string>(
                "greetPerson",
                HybridJsonContext.Default.String,
                ["MAUI"],
                [HybridJsonContext.Default.String]);
            
            LogResult($"C#: JS greetPerson returned: {result}");
        }
        catch (Exception ex)
        {
            LogResult($"C# Error: {ex.Message}");
        }
    }

    /// <summary>
    /// C# → JS: Call getPerson function that returns a complex object
    /// </summary>
    private async void OnCallJsGetPerson(object? sender, EventArgs e)
    {
        try
        {
            LogResult("C#: Calling JS getPerson(123)...");
            
            var person = await hybridWebView.InvokeJavaScriptAsync<Person>(
                "getPerson",
                HybridJsonContext.Default.Person,
                [123],
                [HybridJsonContext.Default.Int32]);
            
            if (person != null)
            {
                LogResult($"C#: JS getPerson returned: Id={person.Id}, Name={person.Name}, Email={person.Email}");
            }
            else
            {
                LogResult("C#: JS getPerson returned null");
            }
        }
        catch (Exception ex)
        {
            LogResult($"C# Error: {ex.Message}");
        }
    }

    /// <summary>
    /// C# → JS: Send raw message
    /// </summary>
    private void OnSendRawMessage(object? sender, EventArgs e)
    {
        var message = $"Hello from C#! Time: {DateTime.Now:HH:mm:ss}";
        LogResult($"C#: Sending raw message: {message}");
        hybridWebView.SendRawMessage(message);
    }

    /// <summary>
    /// JS → C#: Handle raw message received from JavaScript
    /// </summary>
    private void OnRawMessageReceived(object? sender, HybridWebViewRawMessageReceivedEventArgs e)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            LogResult($"C#: Received raw message from JS: {e.Message}");
        });
    }

    /// <summary>
    /// Log a result to the UI
    /// </summary>
    private void LogResult(string message)
    {
        var timestamped = $"[{DateTime.Now:HH:mm:ss}] {message}";
        _results.Insert(0, timestamped);
        
        // Keep only last 10 results
        if (_results.Count > 10)
            _results.RemoveAt(_results.Count - 1);
        
        MainThread.BeginInvokeOnMainThread(() =>
        {
            ResultsLabel.Text = string.Join("\n", _results);
        });
    }
}
