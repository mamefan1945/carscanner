using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

internal class BoolToStringsVariantsConverter : BindableObject, IValueConverter
{
	public string TrueValue { get; set; } = true.ToString();

	public string FalseValue { get; set; } = false.ToString();

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is bool)
		{
			if ((bool)value)
			{
				return TrueValue;
			}
			return FalseValue;
		}
		return FalseValue;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
