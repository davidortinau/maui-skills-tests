namespace TestCustomHandlers;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();

		// Subscribe to text changes to demonstrate both entries work
		BorderlessEntryControl.TextChanged += OnEntryTextChanged;
		RegularEntryControl.TextChanged += OnEntryTextChanged;
	}

	private void OnEntryTextChanged(object? sender, TextChangedEventArgs e)
	{
		var entryType = sender == BorderlessEntryControl ? "Borderless" : "Regular";
		StatusLabel.Text = $"{entryType} Entry text: \"{e.NewTextValue}\"";
	}
}
