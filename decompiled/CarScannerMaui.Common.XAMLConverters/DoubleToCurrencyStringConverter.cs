using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

internal class DoubleToCurrencyStringConverter : IValueConverter
{
	public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		if (value is double num)
		{
			NumberFormatInfo numberFormatInfo = (NumberFormatInfo)culture.NumberFormat.Clone();
			numberFormatInfo.CurrencySymbol = "";
			return num.ToString("C", numberFormatInfo);
		}
		return BindableProperty.UnsetValue;
	}

	public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
