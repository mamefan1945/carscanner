using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

internal class BoolToIntConverter : IValueConverter
{
	public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		if (value is bool)
		{
			if ((bool)value)
			{
				return 1;
			}
			return 0;
		}
		return 0;
	}

	public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		if (value is int)
		{
			if ((int)value == 0)
			{
				return false;
			}
			return true;
		}
		return false;
	}
}
