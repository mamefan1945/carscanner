using System;
using System.Globalization;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

internal class TrueToRedColorConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		AppTheme requestedTheme = Application.Current.RequestedTheme;
		if (requestedTheme != AppTheme.Light && requestedTheme == AppTheme.Dark)
		{
			if ((bool)value)
			{
				return Application.Current.Resources["DarkError"];
			}
			return Application.Current.Resources["DarkTextPrimary"];
		}
		if ((bool)value)
		{
			return Application.Current.Resources["LightError"];
		}
		return Application.Current.Resources["LightTextPrimary"];
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
