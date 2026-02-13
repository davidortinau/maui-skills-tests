using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps;

namespace TestMaps;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
		AddPinAndMoveToLocation();
	}

	private void AddPinAndMoveToLocation()
	{
		// Microsoft HQ location
		var microsoftHQ = new Location(47.6423, -122.1391);
		
		// Create a pin
		var pin = new Pin
		{
			Label = "Microsoft HQ",
			Address = "One Microsoft Way, Redmond, WA",
			Location = microsoftHQ,
			Type = PinType.Place
		};
		
		// Add pin to map
		map.Pins.Add(pin);
		
		// Move the map to show the pin location
		var mapSpan = MapSpan.FromCenterAndRadius(microsoftHQ, Distance.FromKilometers(2));
		map.MoveToRegion(mapSpan);
	}
}
