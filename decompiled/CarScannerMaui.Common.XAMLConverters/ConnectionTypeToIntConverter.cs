using System;
using System.Globalization;
using CarScannerMaui.Settings;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

public class ConnectionTypeToIntConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		ConnectionTypes connectionTypes = (ConnectionTypes)value;
		if (OperatingSystem.IsIOS())
		{
			return connectionTypes switch
			{
				ConnectionTypes.BluetoothLE => (object)1, 
				ConnectionTypes.MFI_OBDLinkMXPlus => 2, 
				_ => 0, 
			};
		}
		if (OperatingSystem.IsAndroid())
		{
			return connectionTypes switch
			{
				ConnectionTypes.BluetoothLE => (object)1, 
				ConnectionTypes.WiFi => 0, 
				_ => 2, 
			};
		}
		return (int)connectionTypes;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		int num = (int)value;
		if (OperatingSystem.IsIOS())
		{
			switch (num)
			{
			case 0:
				return ConnectionTypes.WiFi;
			case 1:
				return ConnectionTypes.BluetoothLE;
			case 2:
				return ConnectionTypes.MFI_OBDLinkMXPlus;
			}
		}
		else if (OperatingSystem.IsAndroid())
		{
			return num switch
			{
				0 => (object)ConnectionTypes.WiFi, 
				1 => ConnectionTypes.BluetoothLE, 
				_ => ConnectionTypes.Bluetooth, 
			};
		}
		return (ConnectionTypes)num;
	}
}
