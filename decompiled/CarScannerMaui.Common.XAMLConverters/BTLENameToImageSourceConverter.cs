using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

internal class BTLENameToImageSourceConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		string text = value as string;
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		string[] array = new string[32]
		{
			"obd", "OBDII", "Micro Mechanic", "IOS-Vlink", "VEEPEAK", "Viecar", "Carista", "OBDBLE", "SCANEX", "OBDII iOS",
			"TECAR", "UniCarScan iOS", "FIXD", "JDY-08", "Autophix 3210", "CACAGOO OBD-II", "BAST", "JDY", "Kiwi", "Ycle Ast",
			"CarScanX", "IOS-MAOZUA", "Ia``", "JUTA OBD II IOS", "L4-Automati", "MicroTech", "PP2145", "SPD SCAN", "SwiSys", "WSIIROON OBDII",
			"Rokodil", "ScanWill X2"
		};
		foreach (string value2 in array)
		{
			if (text.IndexOf(value2, 0, StringComparison.InvariantCultureIgnoreCase) >= 0)
			{
				return "elm327icon.png";
			}
		}
		return "";
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
