using System;
using System.Globalization;
using CarScannerMaui.Dashboard;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

internal class DashboardItemTypeToLocalizedTitleConverter : IValueConverter
{
	public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		if (value is DashboardItemTypes dashboardItemTypes)
		{
			return App.LocalizationManager["DashboardItemEditor_ItemType_" + dashboardItemTypes];
		}
		return string.Empty;
	}

	public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
