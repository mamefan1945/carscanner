using Microsoft.Maui;

namespace CarScannerMaui.Controls;

public class SettingsButton : SettingsItemBase
{
	public SettingsButton()
	{
		_TitleLabel.HorizontalTextAlignment = TextAlignment.Center;
		Padding = new Thickness(0.0, 10.0);
	}
}
