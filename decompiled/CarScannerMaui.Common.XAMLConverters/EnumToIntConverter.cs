using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

public class EnumToIntConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			return (int)value;
		}
		catch
		{
			return 0;
		}
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			int value2 = (int)value;
			return Enum.ToObject(targetType, value2);
		}
		catch
		{
			return Enum.ToObject(targetType, 0);
		}
	}
}
