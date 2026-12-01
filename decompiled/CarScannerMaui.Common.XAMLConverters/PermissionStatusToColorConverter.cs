using System;
using System.Globalization;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Common.XAMLConverters;

internal class PermissionStatusToColorConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if ((PermissionStatus)value == PermissionStatus.Granted)
		{
			return (Color)Application.Current.Resources["LightSuccess"];
		}
		return (Color)Application.Current.Resources["LightError"];
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
