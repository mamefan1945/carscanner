using System;
using System.Globalization;
using CarScannerMaui.Settings;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

public class VolumeUnitConverter : IValueConverter
{
	private const double LitersPerUSGallon = 3.78541;

	private const double LitersPerImperialGallon = 4.54609;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(value is double num))
		{
			return value;
		}
		if (SharedSettings.Current.UseLitersForVolume)
		{
			return num;
		}
		double num2 = (SharedSettings.Current.UseUSGallon ? 3.78541 : 4.54609);
		return num / num2;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(value is double num))
		{
			return value;
		}
		if (SharedSettings.Current.UseLitersForVolume)
		{
			return num;
		}
		double num2 = (SharedSettings.Current.UseUSGallon ? 3.78541 : 4.54609);
		return num * num2;
	}
}
