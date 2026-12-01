using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

internal class StringIENumerableToStringConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		string value2 = "; ";
		if (parameter != null && parameter is string)
		{
			value2 = (string)parameter;
		}
		if (value is IEnumerable<string> enumerable)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string item in enumerable)
			{
				stringBuilder.Append(item);
				stringBuilder.Append(value2);
			}
			return stringBuilder.ToString();
		}
		return "";
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
