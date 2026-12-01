using System;
using System.Globalization;
using Microsoft.Maui;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

internal class ThicknessToDoubleConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return ((Thickness)value).Left;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is double)
		{
			return new Thickness((double)value);
		}
		if (value is int)
		{
			return new Thickness((int)value);
		}
		return BindableProperty.UnsetValue;
	}
}
