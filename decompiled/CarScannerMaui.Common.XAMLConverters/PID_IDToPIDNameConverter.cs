using System;
using System.Globalization;
using System.Linq;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.ViewModels;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

public class PID_IDToPIDNameConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value != null && value is int)
		{
			int id = (int)value;
			PID pID;
			if (id < 1001)
			{
				pID = App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID2) => pID2.Id == id);
			}
			else
			{
				pID = CustomPIDViewModel.CurrentCustom.PidCollection.FirstOrDefault((CustomPID customPID) => customPID.Id == id);
				if (pID == null)
				{
					pID = CustomPIDViewModel.CurrentProfile.PidCollection.FirstOrDefault((CustomPID customPID) => customPID.Id == id);
				}
			}
			if (pID == null)
			{
				return PID.Empty.Name;
			}
			return pID.Name;
		}
		return PID.Empty.Name;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value != null && value is PID)
		{
			return (value as PID).Id;
		}
		return PID.Empty.Id;
	}
}
