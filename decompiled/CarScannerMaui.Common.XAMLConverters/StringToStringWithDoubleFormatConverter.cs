using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

internal class StringToStringWithDoubleFormatConverter : IValueConverter
{
	public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		if (value is string s)
		{
			string text = ((parameter == null || !(parameter is string text2)) ? "0.##" : text2);
			if (double.TryParse(s, out var result))
			{
				return result.ToString(text);
			}
		}
		return value;
	}

	public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
