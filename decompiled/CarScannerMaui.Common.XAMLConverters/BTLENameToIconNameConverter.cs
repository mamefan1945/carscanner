using System;
using System.Globalization;
using CarScannerMaui.ViewModels;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

internal class BTLENameToIconNameConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is string text && !string.IsNullOrEmpty(text) && BTLEDeviceSelectorViewModel.IsDeviceKnownBTLEAdapter(text))
		{
			return "elm327icon.png";
		}
		return "";
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
