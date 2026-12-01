using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

internal class IntToStringInItemsConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		IEnumerable<string> source = (IEnumerable<string>)parameter;
		int index = (int)value;
		return source.ElementAt(index);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		IEnumerable<string> source = (IEnumerable<string>)parameter;
		string item = (string)value;
		return source.ToList().IndexOf(item);
	}
}
