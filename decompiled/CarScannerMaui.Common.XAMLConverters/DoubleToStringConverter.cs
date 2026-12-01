using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

public class DoubleToStringConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		string text = "0.00";
		if (parameter != null && parameter is string)
		{
			text = (string)parameter;
		}
		if (value is double num)
		{
			return num.ToString(text);
		}
		return 0.0;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is string)
		{
			double result = 0.0;
			string text = value as string;
			text = text.Replace(".", CultureInfo.CurrentUICulture.NumberFormat.NumberDecimalSeparator).Replace(",", CultureInfo.CurrentUICulture.NumberFormat.NumberDecimalSeparator);
			if (string.IsNullOrEmpty(text) || text.EndsWith(CultureInfo.CurrentUICulture.NumberFormat.NumberDecimalSeparator))
			{
				return Binding.DoNothing;
			}
			if (double.TryParse(text, out result))
			{
				return result;
			}
			return BindableProperty.UnsetValue;
		}
		return BindableProperty.UnsetValue;
	}
}
