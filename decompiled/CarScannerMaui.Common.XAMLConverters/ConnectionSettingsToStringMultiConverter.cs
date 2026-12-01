using System;
using System.Globalization;
using CarScannerMaui.Settings;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

internal class ConnectionSettingsToStringMultiConverter : IMultiValueConverter
{
	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		switch (SharedSettings.Current.ConnectionType)
		{
		case ConnectionTypes.WiFi:
			return "Wi-Fi: " + SharedSettings.Current.WiFiServer + ":" + SharedSettings.Current.WiFiPort;
		case ConnectionTypes.Bluetooth:
		case ConnectionTypes.MFI_OBDLinkMXPlus:
			if (string.IsNullOrEmpty(SharedSettings.Current.BTDeviceName))
			{
				return "Bluetooth";
			}
			return "Bluetooth: " + SharedSettings.Current.BTDeviceName;
		case ConnectionTypes.BluetoothLE:
			if (string.IsNullOrEmpty(SharedSettings.Current.BTLEDeviceName))
			{
				return "Bluetooth LE (4.0)";
			}
			return "Bluetooth LE (4.0): " + SharedSettings.Current.BTLEDeviceName;
		default:
			return "";
		}
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
