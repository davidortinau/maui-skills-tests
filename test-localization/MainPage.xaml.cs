using System.Globalization;
using TestLocalization.Resources.Strings;

namespace TestLocalization;

public partial class MainPage : ContentPage
{
	int count = 0;
	bool isSpanish = false;

	public MainPage()
	{
		InitializeComponent();
		UpdateCultureLabel();
	}

	private void UpdateCultureLabel()
	{
		var culture = LocalizationResourceManager.Instance.CurrentCulture;
		CultureLabel.Text = string.Format(AppResources.CurrentCulture, culture.DisplayName);
	}

	private void OnCounterClicked(object? sender, EventArgs e)
	{
		count++;

		if (count == 1)
			CounterBtn.Text = string.Format(AppResources.ClickedOnce, count);
		else
			CounterBtn.Text = string.Format(AppResources.ClickedMultiple, count);

		SemanticScreenReader.Announce(CounterBtn.Text);
	}

	private void OnSwitchLanguageClicked(object? sender, EventArgs e)
	{
		isSpanish = !isSpanish;
		var newCulture = new CultureInfo(isSpanish ? "es" : "en-US");
		LocalizationResourceManager.Instance.SetCulture(newCulture);
		
		UpdateCultureLabel();
		
		// Reset counter button text
		if (count == 0)
			CounterBtn.Text = AppResources.ButtonText;
		else if (count == 1)
			CounterBtn.Text = string.Format(AppResources.ClickedOnce, count);
		else
			CounterBtn.Text = string.Format(AppResources.ClickedMultiple, count);

		// Update switch button text
		SwitchLanguageBtn.Text = isSpanish ? AppResources.SwitchToEnglish : AppResources.SwitchToSpanish;
	}
}
