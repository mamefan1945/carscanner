using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

internal class Double0_1To0_100Converter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return (int)(System.Convert.ToDouble(value, CultureInfo.InvariantCulture) * 100.0);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null)
		{
			return BindableProperty.UnsetValue;
		}
		return System.Convert.ToDouble(value, CultureInfo.InvariantCulture) / 100.0;
	}
}
