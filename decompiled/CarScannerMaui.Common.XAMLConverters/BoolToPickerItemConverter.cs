using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

public class BoolToPickerItemConverter : IValueConverter
{
	private static List<string> _Items;

	public static List<string> Items
	{
		get
		{
			if (_Items == null)
			{
				string item = "";
				string item2 = "";
				_Items = new List<string> { item, item2 };
			}
			return _Items;
		}
	}

	public List<string> ItemsS => Items;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value != null && value is bool)
		{
			if ((bool)value)
			{
				return Items[0];
			}
			return Items[1];
		}
		return false;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value != null && value is string)
		{
			if ((string)value == Items[0])
			{
				return true;
			}
			return false;
		}
		return false;
	}
}
