using System;
using System.Globalization;
using CarScannerMaui.Dashboard.Models;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

internal class ExcludeInfinityFromDoubleConverterAndLimitToBlueLineFinish : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is double num)
		{
			if (parameter != null && parameter is ContentView)
			{
				if (!((parameter as ContentView).BindingContext is DashboardItem { Minimum: var num2 } dashboardItem))
				{
					return 0.0;
				}
				if (dashboardItem.GaugeBlueRangeVisible)
				{
					num2 = dashboardItem.GaugeBlueRangeEndValue;
				}
				if (double.IsInfinity(num))
				{
					return num2;
				}
				if (double.IsNaN(num))
				{
					return dashboardItem.Minimum;
				}
				if (num < dashboardItem.Minimum)
				{
					return dashboardItem.Minimum;
				}
				if (num > num2)
				{
					return num2;
				}
				return num;
			}
			if (double.IsInfinity(num) || double.IsNaN(num) || double.IsPositiveInfinity(num) || double.IsNegativeInfinity(num))
			{
				return int.MaxValue;
			}
			return num;
		}
		return 0;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
