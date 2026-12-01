using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

public class BoolConverterAlwaysTrueOnIOS : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (OperatingSystem.IsIOS())
		{
			return true;
		}
		return value;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
