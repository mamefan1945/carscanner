using System;
using System.Globalization;
using CarScannerMaui.OBD2;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

public class DTCReadingModeToIntConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is DTCReadingMode)
		{
			return (int)(DTCReadingMode)value;
		}
		return 0;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is int)
		{
			return (DTCReadingMode)value;
		}
		return DTCReadingMode.Auto;
	}
}
