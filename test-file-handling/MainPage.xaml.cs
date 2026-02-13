namespace TestFileHandling;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnPickFileClicked(object? sender, EventArgs e)
    {
        try
        {
            var result = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Select a file"
            });

            if (result is not null)
            {
                DisplayFileInfo(result);
                FileContentsLabel.Text = "(use 'Pick a Text File' to read contents)";
                StatusLabel.Text = "File selected successfully!";
                StatusLabel.TextColor = Colors.Green;
            }
            else
            {
                StatusLabel.Text = "File selection cancelled.";
                StatusLabel.TextColor = Colors.Orange;
            }
        }
        catch (Exception ex)
        {
            StatusLabel.Text = $"Error: {ex.Message}";
            StatusLabel.TextColor = Colors.Red;
        }
    }

    private async void OnPickTextFileClicked(object? sender, EventArgs e)
    {
        try
        {
            // Custom file type for text files
            var textFileType = new FilePickerFileType(
                new Dictionary<DevicePlatform, IEnumerable<string>>
                {
                    { DevicePlatform.Android, new[] { "text/plain", "application/json", "text/xml" } },
                    { DevicePlatform.iOS, new[] { "public.plain-text", "public.json", "public.xml" } },
                    { DevicePlatform.macOS, new[] { "public.plain-text", "public.json", "public.xml" } },
                    { DevicePlatform.WinUI, new[] { ".txt", ".json", ".xml", ".cs", ".md" } }
                });

            var result = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Select a text file",
                FileTypes = textFileType
            });

            if (result is not null)
            {
                DisplayFileInfo(result);
                
                // Read file contents using OpenReadAsync (best practice)
                using var stream = await result.OpenReadAsync();
                using var reader = new StreamReader(stream);
                string contents = await reader.ReadToEndAsync();
                
                // Truncate for display
                FileContentsLabel.Text = contents.Length > 500 
                    ? contents[..500] + "..." 
                    : contents;
                
                StatusLabel.Text = $"File read successfully! ({contents.Length} characters)";
                StatusLabel.TextColor = Colors.Green;
            }
            else
            {
                StatusLabel.Text = "File selection cancelled.";
                StatusLabel.TextColor = Colors.Orange;
            }
        }
        catch (Exception ex)
        {
            StatusLabel.Text = $"Error: {ex.Message}";
            StatusLabel.TextColor = Colors.Red;
        }
    }

    private async void OnSaveFileClicked(object? sender, EventArgs e)
    {
        try
        {
            string fileName = $"sample_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
            string filePath = Path.Combine(FileSystem.Current.AppDataDirectory, fileName);
            
            string content = $"""
                Sample File Created by File Handling Test
                Created: {DateTime.Now:F}
                AppDataDirectory: {FileSystem.Current.AppDataDirectory}
                CacheDirectory: {FileSystem.Current.CacheDirectory}
                
                This file demonstrates saving to FileSystem.AppDataDirectory.
                """;
            
            await File.WriteAllTextAsync(filePath, content);
            
            // Display the saved file info
            FileNameLabel.Text = $"Name: {fileName}";
            FilePathLabel.Text = $"Path: {filePath}";
            ContentTypeLabel.Text = "Type: text/plain";
            FileContentsLabel.Text = content;
            
            StatusLabel.Text = $"File saved to AppDataDirectory!";
            StatusLabel.TextColor = Colors.Green;
        }
        catch (Exception ex)
        {
            StatusLabel.Text = $"Error saving file: {ex.Message}";
            StatusLabel.TextColor = Colors.Red;
        }
    }

    private void DisplayFileInfo(FileResult result)
    {
        FileNameLabel.Text = $"Name: {result.FileName}";
        FilePathLabel.Text = $"Path: {result.FullPath}";
        ContentTypeLabel.Text = $"Type: {result.ContentType}";
    }
}
