using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

internal class EnumValueToFalseConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		int num = (int)value;
		int num2 = 0;
		if (parameter is string)
		{
			num2 = int.Parse(parameter as string);
		}
		else if (parameter is int)
		{
			num2 = (int)parameter;
		}
		else if (parameter is double)
		{
			num2 = (int)(double)parameter;
		}
		if (num == num2)
		{
			return false;
		}
		return true;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
