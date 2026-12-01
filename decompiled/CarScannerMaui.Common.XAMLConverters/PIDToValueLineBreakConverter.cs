using System;
using System.Globalization;
using CarScannerMaui.OBD2.PIDS;
using Microsoft.Maui;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

public class PIDToValueLineBreakConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null)
		{
			return LineBreakMode.NoWrap;
		}
		if (value is IPIDFloatValue iPIDFloatValue)
		{
			if (string.IsNullOrEmpty(iPIDFloatValue.TextValueVariants))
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
