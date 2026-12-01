using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

public sealed class PositiveDoubleToBoolConverter : IValueConverter
{
	public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		bool flag;
		if (value is double num)
		{
			flag = double.IsFinite(num) && num > 0.0;
		}
		else
		{
			flag = ((value is float num2) ? (float.IsFinite(num2) && num2 > 0f) : (value is int num3 && num3 > 0));
		}
		return flag;
	}

	public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
