using System;
using System.Globalization;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Common.XAMLConverters;

internal class BoolToColorVariantsConverter : IValueConverter
{
	public Color TrueValue { get; set; } = Colors.Green;

	public Color FalseValue { get; set; } = Colors.Red;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is bool)
		{
			if ((bool)value)
			{
				return TrueValue;
			}
			return FalseValue;
		}
		return FalseValue;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
