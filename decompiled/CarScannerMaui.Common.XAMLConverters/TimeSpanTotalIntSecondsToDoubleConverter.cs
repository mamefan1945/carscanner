using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

public class TimeSpanTotalIntSecondsToDoubleConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is TimeSpan timeSpan)
		{
			return timeSpan.TotalSeconds;
		}
		return 15;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is double)
		{
			return TimeSpan.FromSeconds((double)value);
		}
		return 1;
	}
}
