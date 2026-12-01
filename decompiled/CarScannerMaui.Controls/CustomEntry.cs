using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Controls;

public class CustomEntry : Entry
{
	public static readonly BindableProperty IOS_BorderStyleProperty = BindableProperty.Create("IOS_BorderStyle", typeof(EntryBorderStyle), typeof(CustomEntry), EntryBorderStyle.None);

	public static readonly BindableProperty IOS_BorderColorProperty = BindableProperty.Create("IOS_BorderColor", typeof(Color), typeof(CustomEntry), Colors.Transparent);

	public EntryBorderStyle IOS_BorderStyle
	{
		get
		{
			return (EntryBorderStyle)GetValue(IOS_BorderStyleProperty);
		}
		set
		{
			SetValue(IOS_BorderStyleProperty, value);
		}
	}

	public Color IOS_BorderColor
	{
		get
		{
			return (Color)GetValue(IOS_BorderColorProperty);
		}
		set
		{
			SetValue(IOS_BorderColorProperty, value);
		}
	}

	public CustomEntry()
	{
		if (DeviceInfo.Platform == DevicePlatform.iOS || DeviceInfo.Platform == DevicePlatform.MacCatalyst || DeviceInfo.Platform == DevicePlatform.macOS)
		{
			Margin = new Thickness(0.0, 5.0);
		}
	}
}
