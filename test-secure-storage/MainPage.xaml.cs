using TestSecureStorage.Services;

namespace TestSecureStorage;

public partial class MainPage : ContentPage
{
	private const string TokenKey = "user_token";
	private readonly ISecureStorageService _secureStorage;

	public MainPage(ISecureStorageService secureStorage)
	{
		InitializeComponent();
		_secureStorage = secureStorage;
		
		// Load existing value on startup
		Loaded += async (s, e) => await LoadStoredValueAsync();
	}

	private async void OnSaveClicked(object? sender, EventArgs e)
	{
		try
		{
			var value = TokenEntry.Text;
			
			if (string.IsNullOrWhiteSpace(value))
			{
				UpdateStatus("Please enter a value to save.", Colors.Orange);
				return;
			}

			await _secureStorage.SetAsync(TokenKey, value);
			UpdateStatus("✓ Value saved securely!", Colors.Green);
			await LoadStoredValueAsync();
			TokenEntry.Text = string.Empty;
		}
		catch (Exception ex)
		{
			UpdateStatus($"✗ Error saving: {ex.Message}", Colors.Red);
		}
	}

	private async void OnLoadClicked(object? sender, EventArgs e)
	{
		try
		{
			await LoadStoredValueAsync();
			UpdateStatus("✓ Value loaded from secure storage.", Colors.Green);
		}
		catch (Exception ex)
		{
			UpdateStatus($"✗ Error loading: {ex.Message}", Colors.Red);
		}
	}

	private void OnRemoveClicked(object? sender, EventArgs e)
	{
		try
		{
			bool removed = _secureStorage.Remove(TokenKey);
			
			if (removed)
			{
				StoredValueLabel.Text = "(none)";
				StoredValueLabel.TextColor = Colors.Gray;
				UpdateStatus("✓ Value removed from secure storage.", Colors.Green);
			}
			else
			{
				UpdateStatus("No value was stored to remove.", Colors.Orange);
			}
		}
		catch (Exception ex)
		{
			UpdateStatus($"✗ Error removing: {ex.Message}", Colors.Red);
		}
	}

	private async Task LoadStoredValueAsync()
	{
		var storedValue = await _secureStorage.GetAsync(TokenKey);
		
		if (!string.IsNullOrEmpty(storedValue))
		{
			StoredValueLabel.Text = storedValue;
			StoredValueLabel.TextColor = Colors.Black;
		}
		else
		{
			StoredValueLabel.Text = "(none)";
			StoredValueLabel.TextColor = Colors.Gray;
		}
	}

	private void UpdateStatus(string message, Color color)
	{
		StatusLabel.Text = message;
		StatusLabel.TextColor = color;
	}
}
