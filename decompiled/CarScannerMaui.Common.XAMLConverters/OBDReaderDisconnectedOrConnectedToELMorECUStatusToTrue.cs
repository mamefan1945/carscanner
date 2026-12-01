using System;
using System.Globalization;
using CarScannerMaui.OBD2;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

public class OBDReaderDisconnectedOrConnectedToELMorECUStatusToTrue : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		OBDDataReaderStatus oBDDataReaderStatus = (OBDDataReaderStatus)value;
		if (oBDDataReaderStatus == OBDDataReaderStatus.ConnectedToECU || oBDDataReaderStatus == OBDDataReaderStatus.ConnectedToELM || oBDDataReaderStatus == OBDDataReaderStatus.Disconnected)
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
