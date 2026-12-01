using System;
using System.Globalization;
using Microsoft.Maui;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

internal class CornerRadiusToThicknessConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		Thickness thickness = (Thickness)value;
		return new CornerRadius(thickness.Top, thickness.Right, thickness.Left, thickness.Bottom);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		CornerRadius cornerRadius = (CornerRadius)value;
		return new Thickness(cornerRadius.BottomLeft, cornerRadius.TopLeft, cornerRadius.TopRight, cornerRadius.BottomRight);
	}
}
