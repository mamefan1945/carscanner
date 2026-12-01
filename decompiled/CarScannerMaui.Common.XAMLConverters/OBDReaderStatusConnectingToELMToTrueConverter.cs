using System;
using System.Globalization;
using CarScannerMaui.OBD2;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

internal class OBDReaderStatusConnectingToELMToTrueConverter : IValueConverter
{
	public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		if (value is OBDDataReaderStatus oBDDataReaderStatus && oBDDataReaderStatus == OBDDataReaderStatus.ConnectingToELM)
		{
			return true;
		}
		return false;
	}

	public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
