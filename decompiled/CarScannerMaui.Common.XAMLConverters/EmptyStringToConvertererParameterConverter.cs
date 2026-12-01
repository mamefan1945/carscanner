using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

internal class EmptyStringToConvertererParameterConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (string.IsNullOrEmpty(value as string))
		{
			return parameter;
		}
		return value;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
