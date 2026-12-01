using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.Settings;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

public class ZeroConsumptionPIDIdtoPIDConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		List<PID> zeroConsumptionPIDCollection = SharedSettings.Current.ZeroConsumptionPIDCollection;
		if (value is int)
		{
			int id = (int)value;
			PID pID = zeroConsumptionPIDCollection.FirstOrDefault((PID pID2) => pID2.Id == id);
			if (pID == null)
			{
				pID = zeroConsumptionPIDCollection.FirstOrDefault();
			}
			return pID;
		}
		return zeroConsumptionPIDCollection.FirstOrDefault();
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null)
		{
			return BindableProperty.UnsetValue;
		}
		if (value is PID)
		{
			return (value as PID).Id;
		}
		return -1;
	}
}
