using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

internal class VagCodingPlatformToTrueConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is string)
		{
			switch ((string)value)
			{
			case "PQ26":
			case "YETI":
			case "MQB":
			case "MLB-EVO-A4B9":
			case "FABIANJ":
			case "PQ26NEWRAPID2020":
			case "TNFFL":
			case "TIGUAN1FL":
				return true;
			}
		}
		return false;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
