using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

internal class SkipCyclesIntToPriorityStringConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return "1/" + ((int)value + 1);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return int.Parse(((string)value).Substring(2)) - 1;
	}
}
