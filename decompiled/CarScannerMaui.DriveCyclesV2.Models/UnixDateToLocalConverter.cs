using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.DriveCyclesV2.Models;

public sealed class UnixDateToLocalConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is long milliseconds)
		{
			return DateTimeOffset.FromUnixTimeMilliseconds(milliseconds).ToLocalTime().DateTime;
		}
		return DateTime.MinValue;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotSupportedException();
	}
}
