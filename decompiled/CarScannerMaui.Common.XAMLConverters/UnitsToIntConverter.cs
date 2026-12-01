using System;
using System.Globalization;
using CarScannerMaui.OBD2.PIDS;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

public class UnitsToIntConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null)
		{
			return null;
		}
		return (int)(UnitsHelper.Units)value;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null)
		{
			return null;
		}
		return (UnitsHelper.Units)(int)value;
	}
}
