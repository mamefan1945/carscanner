using System;
using System.Globalization;
using Microsoft.Maui;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

public class FloatItemToLineBreakModeConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is bool)
		{
			if ((bool)value)
			{
				return LineBreakMode.NoWrap;
			}
			return LineBreakMode.WordWrap;
		}
		return LineBreakMode.WordWrap;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
