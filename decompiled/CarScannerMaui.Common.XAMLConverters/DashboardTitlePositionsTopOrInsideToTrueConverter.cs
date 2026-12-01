using System;
using System.Globalization;
using CarScannerMaui.Controls;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

internal class DashboardTitlePositionsTopOrInsideToTrueConverter : IValueConverter
{
	public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		if (value is DashboardItemTitlePositions dashboardItemTitlePositions && (dashboardItemTitlePositions == DashboardItemTitlePositions.Top || dashboardItemTitlePositions == DashboardItemTitlePositions.Inside))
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
