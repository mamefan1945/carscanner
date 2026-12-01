using System;
using System.Globalization;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Common.XAMLConverters;

public class ColorToHexStringConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(value is Color))
		{
			return string.Empty;
		}
		Color color2 = ((!(value is Color)) ? null : ((Color)value));
		int num = (int)(color2.Alpha * 255f);
		int num2 = (int)(color2.Red * 255f);
		int num3 = (int)(color2.Green * 255f);
		int num4 = (int)(color2.Blue * 255f);
		return num.ToString("X2", CultureInfo.InvariantCulture) + num2.ToString("X2", CultureInfo.InvariantCulture) + num3.ToString("X2", CultureInfo.InvariantCulture) + num4.ToString("X2", CultureInfo.InvariantCulture);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is string text)
		{
			if (text.Length != 8)
			{
				return Binding.DoNothing;
			}
			if (uint.TryParse(text, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result))
			{
				return Color.FromUint(result);
			}
			return Binding.DoNothing;
		}
		return Binding.DoNothing;
	}
}
