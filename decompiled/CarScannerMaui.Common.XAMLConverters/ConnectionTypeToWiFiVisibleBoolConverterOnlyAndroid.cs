using System;
using System.Globalization;
using CarScannerMaui.Settings;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

internal class ConnectionTypeToWiFiVisibleBoolConverterOnlyAndroid : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!OperatingSystem.IsAndroid())
		{
			return false;
		}
		if ((ConnectionTypes)value == ConnectionTypes.WiFi)
		{
			return true;
		}
		return false;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
