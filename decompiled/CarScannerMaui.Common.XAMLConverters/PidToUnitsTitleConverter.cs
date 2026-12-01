using System;
using System.Globalization;
using CarScannerMaui.OBD2.PIDS;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

internal class PidToUnitsTitleConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		IPID iPID = (IPID)value;
		if (iPID is IPIDFloatValue)
		{
			IPIDFloatValue iPIDFloatValue = (IPIDFloatValue)iPID;
			UnitsHelper.Units customUnit = iPID.CustomUnit;
			if (customUnit == UnitsHelper.Units.None)
			{
				return UnitsHelper.GetCaption(iPIDFloatValue.Units);
			}
			if (customUnit == UnitsHelper.Units.None)
			{
				return Translate.GetString("pid_Units_None");
			}
			return UnitsHelper.GetCaptionInvariant(customUnit);
		}
		return "";
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
