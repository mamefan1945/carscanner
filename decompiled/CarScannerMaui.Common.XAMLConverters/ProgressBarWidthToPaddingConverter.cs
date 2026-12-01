using System;
using System.Globalization;
using Microsoft.Maui;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

public class ProgressBarWidthToPaddingConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is double && parameter is double)
		{
			double num = (double)value;
			double num2 = (double)parameter;
			return new Thickness(num * num2 / 100.0, 0.0);
		}
		return default(Thickness);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
