using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using CarScannerMaui.Controls;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

public class EnumOptionValueConverter<T> : IValueConverter where T : Enum
{
	public virtual IList Source { get; set; }

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(value is T val) || Source == null)
		{
			return null;
		}
		foreach (object item in Source)
		{
			if (item is EnumOption<T> enumOption && EqualityComparer<T>.Default.Equals(enumOption.Value, val))
			{
				return enumOption;
			}
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is EnumOption<T> enumOption)
		{
			return enumOption.Value;
		}
		return null;
	}
}
