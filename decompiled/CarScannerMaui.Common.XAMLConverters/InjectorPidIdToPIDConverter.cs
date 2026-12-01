using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.Settings;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

public class InjectorPidIdToPIDConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		List<PID> injectorPIDCollection = SharedSettings.Current.InjectorPIDCollection;
		if (value is int)
		{
			int id = (int)value;
			PID pID = injectorPIDCollection.FirstOrDefault((PID pID2) => pID2.Id == id);
			if (pID == null)
			{
				pID = injectorPIDCollection.FirstOrDefault();
			}
			return pID;
		}
		return injectorPIDCollection.FirstOrDefault();
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null)
		{
			return 122;
		}
		if (value is PID)
		{
			return (value as PID).Id;
		}
		return 122;
	}
}
