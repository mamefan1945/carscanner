using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.DriveCyclesV2.Models;

public sealed class MicroLitersToLitersConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return (value is long num) ? ((double)num / 1000000.0) : 0.0;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotSupportedException();
	}
}
