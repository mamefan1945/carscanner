using System;
using System.Globalization;
using CarScannerMaui.Controls;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

internal class GaugeNeedleStyleFillToTrueConverter : IValueConverter
{
	public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		if (value is GaugeNeedleStyle gaugeNeedleStyle && (gaugeNeedleStyle == GaugeNeedleStyle.ProgressFill || gaugeNeedleStyle == GaugeNeedleStyle.ProgressFillWithPointer))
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
