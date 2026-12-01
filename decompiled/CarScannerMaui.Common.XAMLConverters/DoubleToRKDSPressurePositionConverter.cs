using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

internal class DoubleToRKDSPressurePositionConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		string text = ((double)value).ToString("0.0", CultureInfo.InvariantCulture);
		string[] array = (string[])parameter;
		if (text == "25.5")
		{
			return 0;
		}
		return Array.IndexOf(array, text);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		int num = (int)value;
		string[] array = (string[])parameter;
		if (num == 0)
		{
			return 25.5;
		}
		return double.Parse(array[num], CultureInfo.InvariantCulture);
	}
}
