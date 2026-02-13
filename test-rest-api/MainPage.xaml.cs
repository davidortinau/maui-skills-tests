using TestRestApi.Services;

namespace TestRestApi;

public partial class MainPage : ContentPage
{
	private readonly IPostApiService _postApiService;

	public MainPage(IPostApiService postApiService)
	{
		InitializeComponent();
		_postApiService = postApiService;
	}

	private async void OnFetchClicked(object? sender, EventArgs e)
	{
		try
		{
			FetchBtn.IsEnabled = false;
			StatusLabel.Text = "Loading posts...";

			var posts = await _postApiService.GetPostsAsync();

			// Display first 10 posts for demo
			PostsCollectionView.ItemsSource = posts.Take(10).ToList();
			StatusLabel.Text = $"Loaded {posts.Count} posts (showing first 10)";
		}
		catch (HttpRequestException ex)
		{
			StatusLabel.Text = $"Network error: {ex.Message}";
		}
		catch (System.Text.Json.JsonException ex)
		{
			StatusLabel.Text = $"Parse error: {ex.Message}";
		}
		finally
		{
			FetchBtn.IsEnabled = true;
		}
	}
}
