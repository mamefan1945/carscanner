using System;
using System.Globalization;
using CarScannerMaui.Dashboard;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

internal class DashboardItemTypeWithTitlePositionsToTrueConverter : IValueConverter
{
	public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		if (value is DashboardItemTypes dashboardItemTypes && (dashboardItemTypes == DashboardItemTypes.TextVertical || (uint)(dashboardItemTypes - 2) <= 3u))
		{
			return true;
		}
		return false;
	}

	public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
