using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

internal class IntToHexConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return ((int)value).ToString("X2");
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		string s = (string)value;
		int result = 0;
		int.TryParse(s, NumberStyles.HexNumber, CultureInfo.InvariantCulture.NumberFormat, out result);
		return result;
	}
}
