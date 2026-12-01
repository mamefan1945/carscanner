using System;
using System.Globalization;
using CarScannerMaui.OBD2.PIDS;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

internal class UnitsToStringInvariantConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null || !(value is UnitsHelper.Units units))
		{
			return null;
		}
		if (units == UnitsHelper.Units.None)
		{
			return Translate.GetString("pid_Units_None");
		}
		return UnitsHelper.GetCaptionInvariant(units);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
