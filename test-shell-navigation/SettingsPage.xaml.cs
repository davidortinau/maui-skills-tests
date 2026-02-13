namespace TestShellNavigation;

[QueryProperty(nameof(Message), "message")]
public partial class SettingsPage : ContentPage
{
    private string _message = string.Empty;
    
    public string Message
    {
        get => _message;
        set
        {
            _message = value;
            if (!string.IsNullOrEmpty(value))
            {
                ParameterLabel.Text = $"Parameter received: {value}";
            }
        }
    }

    public SettingsPage()
    {
        InitializeComponent();
    }
}
