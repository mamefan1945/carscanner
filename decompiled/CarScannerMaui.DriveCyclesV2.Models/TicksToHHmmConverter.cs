using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.DriveCyclesV2.Models;

public sealed class TicksToHHmmConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is long value2)
		{
			return new DateTime(TimeSpan.FromTicks(value2).Ticks).ToString("HH:mm");
		}
		return "00:00";
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotSupportedException();
	}
}
