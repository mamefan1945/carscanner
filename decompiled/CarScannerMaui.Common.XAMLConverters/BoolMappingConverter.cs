using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

public class BoolMappingConverter : IValueConverter
{
	public string TrueValue { get; set; } = true.ToString();

	public string FalseValue { get; set; } = false.ToString();

	public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		if (value == null)
		{
			return BindableProperty.UnsetValue;
		}
		if (value is bool)
		{
			if (!(bool)value)
			{
				return FalseValue;
			}
			return TrueValue;
		}
		return value.ToString();
	}

	public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
