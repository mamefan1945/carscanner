using System;
using System.Globalization;
using CarScannerMaui.Dashboard;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

public class ItemTypeToIndexConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is DashboardItemTypes)
		{
			return (int)(DashboardItemTypes)value;
		}
		return 0;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is int)
		{
			return (DashboardItemTypes)(int)value;
		}
		return DashboardItemTypes.TextVertical;
	}
}
