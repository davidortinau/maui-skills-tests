namespace TestGraphicsDrawing;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
	}

	private void OnRefreshClicked(object? sender, EventArgs e)
	{
		// Trigger redraw of the GraphicsView
		PieChartView.Invalidate();
		SemanticScreenReader.Announce("Chart refreshed");
	}
}
