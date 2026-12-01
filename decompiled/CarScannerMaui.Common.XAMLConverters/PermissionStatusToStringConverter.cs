using System;
using System.Globalization;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

internal class PermissionStatusToStringConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if ((PermissionStatus)value == PermissionStatus.Granted)
		{
			return App.LocalizationManager["common_PermissionGranted"];
		}
		return App.LocalizationManager["common_PermissionNotGranted"];
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
