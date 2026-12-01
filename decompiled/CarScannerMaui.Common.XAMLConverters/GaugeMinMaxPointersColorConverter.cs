using System;
using System.Globalization;
using CarScannerMaui.Dashboard.Models;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Common.XAMLConverters;

public class GaugeMinMaxPointersColorConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (parameter == null)
		{
			return value;
		}
		ContentView contentView = (ContentView)parameter;
		if (contentView.BindingContext == null)
		{
			return value;
		}
		if (!((DashboardItem)contentView.BindingContext).ShowMinMaxPointers)
		{
			return Colors.Transparent;
		}
		return value;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
