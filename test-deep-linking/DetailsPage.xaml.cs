namespace TestDeepLinking;

[QueryProperty(nameof(FullUrl), "url")]
[QueryProperty(nameof(ItemId), "id")]
[QueryProperty(nameof(ItemName), "name")]
public partial class DetailsPage : ContentPage
{
    private string? _fullUrl;
    private string? _itemId;
    private string? _itemName;

    public string? FullUrl
    {
        get => _fullUrl;
        set
        {
            _fullUrl = Uri.UnescapeDataString(value ?? string.Empty);
            UrlLabel.Text = $"Full URL: {_fullUrl}";
        }
    }

    public string? ItemId
    {
        get => _itemId;
        set
        {
            _itemId = Uri.UnescapeDataString(value ?? string.Empty);
            IdLabel.Text = $"ID: {_itemId}";
        }
    }

    public string? ItemName
    {
        get => _itemName;
        set
        {
            _itemName = Uri.UnescapeDataString(value ?? string.Empty);
            NameLabel.Text = $"Name: {_itemName}";
        }
    }

    public DetailsPage()
    {
        InitializeComponent();
    }

    private async void OnBackClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}
