using TestAuthentication.Services;

namespace TestAuthentication;

public partial class MainPage : ContentPage
{
	private readonly IAuthService _authService;

	public MainPage(IAuthService authService)
	{
		InitializeComponent();
		_authService = authService;
		UpdateUI();
	}

	private async void OnLoginClicked(object? sender, EventArgs e)
	{
		SetLoadingState(true);

		try
		{
			var result = await _authService.LoginAsync();

			if (result.Success)
			{
				StatusLabel.Text = "✅ Signed in successfully!";
				UserNameLabel.Text = result.UserName ?? "Unknown user";
				StatusFrame.IsVisible = true;
				SemanticScreenReader.Announce("Successfully signed in");
			}
			else
			{
				StatusLabel.Text = $"❌ {result.ErrorMessage}";
				UserNameLabel.Text = string.Empty;
				StatusFrame.IsVisible = true;
				SemanticScreenReader.Announce($"Sign in failed: {result.ErrorMessage}");
			}
		}
		catch (Exception ex)
		{
			StatusLabel.Text = $"❌ Error: {ex.Message}";
			UserNameLabel.Text = string.Empty;
			StatusFrame.IsVisible = true;
		}
		finally
		{
			SetLoadingState(false);
			UpdateUI();
		}
	}

	private async void OnLogoutClicked(object? sender, EventArgs e)
	{
		SetLoadingState(true);

		try
		{
			await _authService.LogoutAsync();
			StatusLabel.Text = "Signed out successfully";
			UserNameLabel.Text = string.Empty;
			StatusFrame.IsVisible = true;
			SemanticScreenReader.Announce("Successfully signed out");
		}
		catch (Exception ex)
		{
			StatusLabel.Text = $"❌ Error signing out: {ex.Message}";
			StatusFrame.IsVisible = true;
		}
		finally
		{
			SetLoadingState(false);
			UpdateUI();
		}
	}

	private void SetLoadingState(bool isLoading)
	{
		LoadingIndicator.IsRunning = isLoading;
		LoadingIndicator.IsVisible = isLoading;
		LoginBtn.IsEnabled = !isLoading;
		LogoutBtn.IsEnabled = !isLoading;
	}

	private void UpdateUI()
	{
		bool isAuthenticated = _authService.IsAuthenticated;
		LoginBtn.IsVisible = !isAuthenticated;
		LogoutBtn.IsVisible = isAuthenticated;
	}
}
