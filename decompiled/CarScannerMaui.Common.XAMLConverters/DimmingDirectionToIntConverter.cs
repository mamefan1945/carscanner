using System;
using System.Globalization;
using CarScannerMaui.Coding;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

internal class DimmingDirectionToIntConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return (int)value;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return (MQB_LightConfiguration.DimmingDirection)value;
	}
}
