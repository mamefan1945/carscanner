using System;
using System.Globalization;
using CarScannerMaui.Settings;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

public class FuelPriceConverter : IValueConverter
{
	private const decimal LitersPerUSGallon = 3.78541m;

	private const decimal LitersPerImperialGallon = 4.54609m;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(value is decimal num))
		{
			return value;
		}
		if (SharedSettings.Current.UseLitersForVolume)
		{
			return num;
		}
		decimal num2 = (SharedSettings.Current.UseUSGallon ? 3.78541m : 4.54609m);
		return num * num2;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(value is decimal num))
		{
			return value;
		}
		if (SharedSettings.Current.UseLitersForVolume)
		{
			return num;
		}
		decimal num2 = (SharedSettings.Current.UseUSGallon ? 3.78541m : 4.54609m);
		return num / num2;
	}
}
