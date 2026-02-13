namespace TestMediaPicker;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
	}

	private async void OnPickPhotoClicked(object? sender, EventArgs e)
	{
		try
		{
			var photo = await MediaPicker.Default.PickPhotoAsync();
			if (photo is null)
			{
				StatusLabel.Text = "Photo selection cancelled";
				return;
			}

			await DisplaySelectedPhoto(photo);
		}
		catch (Exception ex)
		{
			StatusLabel.Text = $"Error: {ex.Message}";
		}
	}

	private async void OnCapturePhotoClicked(object? sender, EventArgs e)
	{
		try
		{
			if (!MediaPicker.Default.IsCaptureSupported)
			{
				StatusLabel.Text = "Camera capture not supported on this device";
				return;
			}

			var photo = await MediaPicker.Default.CapturePhotoAsync();
			if (photo is null)
			{
				StatusLabel.Text = "Photo capture cancelled";
				return;
			}

			await DisplaySelectedPhoto(photo);
		}
		catch (Exception ex)
		{
			StatusLabel.Text = $"Error: {ex.Message}";
		}
	}

	private async Task DisplaySelectedPhoto(FileResult photo)
	{
		using var stream = await photo.OpenReadAsync();
		var memoryStream = new MemoryStream();
		await stream.CopyToAsync(memoryStream);
		memoryStream.Position = 0;

		SelectedImage.Source = ImageSource.FromStream(() => memoryStream);
		StatusLabel.Text = $"Photo: {photo.FileName}";
	}
}
