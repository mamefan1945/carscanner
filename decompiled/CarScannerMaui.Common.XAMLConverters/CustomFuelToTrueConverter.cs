using System;
using System.Globalization;
using CarScannerMaui.OBD2;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

public class CustomFuelToTrueConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is FuelTypes)
		{
			if ((FuelTypes)value == FuelTypes.Custom)
			{
				return true;
			}
			return false;
		}
		return false;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
