using System;
using System.Globalization;
using CarScannerMaui.Coding;
using CarScannerMaui.OBD2;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

internal class OBDReaderConnectedToECUAndCodingAvailableStatusToTrue : IValueConverter
{
	public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		if (value is OBDDataReaderStatus oBDDataReaderStatus && oBDDataReaderStatus == OBDDataReaderStatus.ConnectedToECU && CodingListModel.IsCodingAvailable(checkVin: true))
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
